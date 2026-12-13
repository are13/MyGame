using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public const string prefabPath = "audio/MusicManager";

    // public static MusicManager instance { get; private set; }

    [Header("Sources")]
    public AudioSource sourceA;
    public AudioSource sourceB;

    [Header("Fade")]
    public float fadeIn = 1.0f;
    public float fadeOut = 1.0f;

    [Header("Volume")]
    [Range(0f, 1f)] public float masterVolume = 1f;

    struct Request
    {
        public Object owner;
        public AudioLoadData track;
    }

    readonly List<Request> requests = new List<Request>();

    AudioLoadData current;
    AudioSource currentSource;
    Coroutine fadeRoutine;
    float duckFactor = 1f;

    public AudioLoadData currentTrack => current;

    // [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    // static void bootstrap()
    // {
    //     if (instance != null) return;

    //     var prefab = Resources.Load<GameObject>(prefabPath);
    //     if (prefab != null)
    //     {
    //         Instantiate(prefab);
    //         return;
    //     }

    //     var go = new GameObject("MusicManager");
    //     go.AddComponent<MusicManager>();
    // }

    void Awake()
    {
        // if (instance != null && instance != this)
        // {
        //     Destroy(gameObject);
        //     return;
        // }

        // instance = this;
        // DontDestroyOnLoad(gameObject);

        // if (sourceA == null) sourceA = createSource("MusicSourceA");
        // if (sourceB == null || sourceB == sourceA) sourceB = createSource("MusicSourceB");
    }

    // AudioSource createSource(string sourceName)
    // {
    //     var go = new GameObject(sourceName);
    //     go.transform.SetParent(transform, false);

    //     var src = go.AddComponent<AudioSource>();
    //     src.playOnAwake = false;
    //     src.loop = true;
    //     src.spatialBlend = 0f;
    //     return src;
    // }

    void OnEnable() { SceneManager.sceneLoaded += onSceneLoaded; }
    void OnDisable() { SceneManager.sceneLoaded -= onSceneLoaded; }
    // void OnDestroy() { if (instance == this) instance = null; }

    void Start()
    {
    }

    void onSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        requests.RemoveAll(r => r.owner == null);

        AudioLoadData sceneTrack = AudioDataInitializer.get(scene.name);
        if (sceneTrack == null)
            Debug.LogWarning($"[Music] {scene.name} has no audioLoadData");

        setSceneRequest(sceneTrack);
        resolve();
    }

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

    public void release(Object owner)
    {
        if (owner == null) return;

        if (requests.RemoveAll(r => r.owner == null || r.owner == owner) > 0) resolve();
    }

    void resolve()
    {
        AudioLoadData target = null;

        for (int i = 0; i < requests.Count; i++)
        {
            if (requests[i].owner == null) continue;

            AudioLoadData track = requests[i].track;
            if (track == null) continue;

            if (target == null || (int)track.priority >= (int)target.priority) target = track;
        }

        if (target == null || current != null && current.id == target.id) return;

        play(target);
    }

    void play(AudioLoadData track)
    {
        if (track.clip == null)
        {
            Debug.LogWarning($"[Music] {track.id} has no clip");
            return;
        }

        //swap sources
        AudioSource next = (currentSource == sourceA) ? sourceB : sourceA;

        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(crossFade(currentSource, next, track));
    }

    IEnumerator crossFade(AudioSource prev, AudioSource next, AudioLoadData track)
    {
        float prevStart = prev != null ? prev.volume : 0f;

        next.clip = track.clip;
        next.loop = track.loop;
        next.spatialBlend = 0f;
        next.volume = 0f;
        next.Play();

        current = track;
        currentSource = next;

        float total = Mathf.Max(fadeIn, fadeOut);
        float timer = 0f;

        while (timer < total)
        {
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

    float targetVolume(AudioLoadData track) => Mathf.Clamp01(track.volume * masterVolume * duckFactor);

    void applyVolume()
    {
        if (fadeRoutine != null) return;
        if (currentSource != null && current != null) currentSource.volume = targetVolume(current);
    }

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
