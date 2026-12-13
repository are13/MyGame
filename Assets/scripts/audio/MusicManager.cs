using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 常驻音乐管理器（不依赖 GameManager，任何场景直接 Play 都能用）。
///
/// · 场景曲：切场景时按"场景名"查 AudioLoadData（id 要等于场景名），同一首则空操作 → 音乐不断。
/// · 战斗曲：由 ZoneManager 之类的东西用 request/release 请求，优先级用 AudioLoadData.priority 比较。
/// · 换曲：两个 AudioSource 交叉淡入淡出，时长是全局值。
/// · 暂停：duck() 压低，不换曲。
///
/// 谁都能调：MusicManager.instance.request(this, track);
/// </summary>
public class MusicManager : MonoBehaviour
{
    //********changed********* 有 prefab 就用 prefab（方便调参）；没有就代码搭一个，保证一定能出声
    public const string prefabPath = "audio/MusicManager";

    public static MusicManager instance { get; private set; }

    [Header("Sources")]
    public AudioSource sourceA;
    public AudioSource sourceB;

    [Header("Fade（全局，秒）")]
    public float fadeIn = 1.0f;
    public float fadeOut = 1.0f;

    [Header("Volume")]
    [Range(0f, 1f)] public float masterVolume = 1f;

    //********changed********* 一条"请求"：谁点的歌 + 点什么歌
    struct Request
    {
        public Object owner;        // UnityEngine.Object：拥有者被销毁后自动失效
        public AudioLoadData track;
    }

    readonly List<Request> requests = new List<Request>();

    AudioLoadData current;          // 正在播的曲子
    AudioSource currentSource;      // 正在用的 source（A 或 B）
    Coroutine fadeRoutine;          // 正在跑的淡入
    bool sceneApplied;              // 首个场景的曲目已经应用过了
    float duckFactor = 1f;          // 1 = 正常，0.5 = 压低

    public AudioLoadData currentTrack => current;

    // ---------------- 启动 ----------------

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void bootstrap()
    {
        if (instance != null) return;

        var prefab = Resources.Load<GameObject>(prefabPath);
        if (prefab != null)
        {
            Instantiate(prefab);
            return;
        }

        //********changed********* 没有 prefab 也能跑：纯代码搭一个
        var go = new GameObject("MusicManager");
        go.AddComponent<MusicManager>();
    }

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        if (sourceA == null) sourceA = createSource("MusicSourceA");
        if (sourceB == null || sourceB == sourceA) sourceB = createSource("MusicSourceB");   //********changed********* 两个 source 必须是不同的，否则交叉淡入会互相打架
    }

    AudioSource createSource(string sourceName)
    {
        var go = new GameObject(sourceName);
        go.transform.SetParent(transform, false);

        var src = go.AddComponent<AudioSource>();
        src.playOnAwake = false;
        src.loop = true;
        src.spatialBlend = 0f;      // 纯 2D，不走空间衰减
        return src;
    }

    void OnEnable() { SceneManager.sceneLoaded += onSceneLoaded; }
    void OnDisable() { SceneManager.sceneLoaded -= onSceneLoaded; }
    void OnDestroy() { if (instance == this) instance = null; }

    void Start()
    {
        //********changed********* 兜底：万一首个场景的 sceneLoaded 早于订阅
        if (!sceneApplied) onSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    // ---------------- 场景曲 ----------------

    void onSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        sceneApplied = true;
        // 上一场景残留的请求：owner 已经被销毁（假 null），清掉
        requests.RemoveAll(r => r.owner == null);

        AudioLoadData sceneTrack = AudioDataInitializer.get(scene.name);
        if (sceneTrack == null)
            Debug.LogWarning($"[Music] 场景 {scene.name} 没有对应的 AudioLoadData（id 要等于场景名）");

        setSceneRequest(sceneTrack);
        resolve();
    }

    // 场景曲固定挂在 this 名下（this 常驻，不会被回收）
    void setSceneRequest(AudioLoadData track)
    {
        for (int i = 0; i < requests.Count; i++)
        {
            if (requests[i].owner != (Object)this) continue;

            if (track == null) requests.RemoveAt(i);
            else requests[i] = new Request { owner = this, track = track };
            return;
        }

        if (track != null) requests.Add(new Request { owner = this, track = track });
    }

    // ---------------- 外部请求 ----------------

    /// <summary>请求播放一首曲子（同一 owner 重复请求会覆盖）。优先级看 track.priority。</summary>
    public void request(Object owner, AudioLoadData track)
    {
        if (owner == null || track == null) return;

        for (int i = 0; i < requests.Count; i++)
        {
            if (requests[i].owner != owner) continue;

            requests[i] = new Request { owner = owner, track = track };
            resolve();
            return;
        }

        requests.Add(new Request { owner = owner, track = track });
        resolve();
    }

    /// <summary>释放自己那一条请求，自动回落到优先级更低的那首（通常是场景曲）。</summary>
    public void release(Object owner)
    {
        if (owner == null) return;

        if (requests.RemoveAll(r => r.owner == null || r.owner == owner) > 0) resolve();
    }

    // ---------------- 决策 ----------------

    void resolve()
    {
        AudioLoadData target = null;

        // 优先级高的赢；同优先级后请求的赢
        for (int i = 0; i < requests.Count; i++)
        {
            if (requests[i].owner == null) continue;

            AudioLoadData track = requests[i].track;
            if (track == null) continue;

            if (target == null || (int)track.priority >= (int)target.priority) target = track;
        }

        if (target == null) return;                                 // 没歌可放 → 保持现状，不静音

        //********changed********* 同一首曲子 → 什么都不做，这就是"切场景不断流"
        if (current != null && current.id == target.id) return;

        play(target);
    }

    // ---------------- 播放 ----------------

    void play(AudioLoadData track)
    {
        if (track.clip == null)
        {
            Debug.LogWarning($"[Music] {track.id} 没有 clip，跳过");
            return;
        }

        // 用上一次没用过的那个 source 播新曲
        AudioSource next = (currentSource == sourceA) ? sourceB : sourceA;

        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(crossFade(currentSource, next, track));
    }

    IEnumerator crossFade(AudioSource prev, AudioSource next, AudioLoadData track)
    {
        float prevStart = prev != null ? prev.volume : 0f;

        next.clip = track.clip;
        next.loop = track.loop;
        next.spatialBlend = 0f;     //********changed********* 强制 2D：prefab 里拖错了也不会被距离衰减
        next.volume = 0f;
        next.Play();

        current = track;
        currentSource = next;

        float total = Mathf.Max(fadeIn, fadeOut);
        float timer = 0f;

        while (timer < total)
        {
            //********changed********* unscaled：暂停时（timeScale = 0）淡入也要能走完
            timer += Time.unscaledDeltaTime;

            if (prev != null)
                prev.volume = Mathf.Lerp(prevStart, 0f, Mathf.Clamp01(timer / Mathf.Max(0.0001f, fadeOut)));

            next.volume = Mathf.Lerp(0f, targetVolume(track), Mathf.Clamp01(timer / Mathf.Max(0.0001f, fadeIn)));

            yield return null;
        }

        if (prev != null)
        {
            prev.Stop();
            prev.volume = 0f;
        }

        next.volume = targetVolume(track);
        fadeRoutine = null;
    }

    // ---------------- 音量 ----------------

    float targetVolume(AudioLoadData track) => Mathf.Clamp01(track.volume * masterVolume * duckFactor);

    void applyVolume()
    {
        if (fadeRoutine != null) return;    // 淡入进行中别抢音量，等它自己收尾
        if (currentSource != null && current != null) currentSource.volume = targetVolume(current);
    }

    /// <summary>压低音乐（暂停/对话）。factor 0~1。</summary>
    public void duck(float factor = 0.5f)
    {
        duckFactor = Mathf.Clamp01(factor);
        applyVolume();
    }

    public void unduck()
    {
        duckFactor = 1f;
        applyVolume();
    }

    public void setMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        applyVolume();
    }
}
