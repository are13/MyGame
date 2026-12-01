


using UnityEngine;
using UnityEngine.Pool;

public class PooledSwordSlash : MonoBehaviour
{
    
    public IObjectPool<PooledSwordSlash> pool;
    Animator animator;
    //******changed******* 不再依赖 ParticleSystem：改用计时器控制这条精灵特效的存活时间，播完就归还对象池
    public float effectDuration = 0.2f;
    float timer;
    bool playing;

    //******changed******* 帧序列改为在 Inspector 里拖好的引用（不走 Resources.Load），spriteRenderer 留空会自动 GetComponent
    public SpriteRenderer spriteRenderer;
    public Sprite[] frames;
    public float frameRate = 20f;
    int frameIndex;
    float frameTimer;

    //******changed******* 原来的 Awake 只是配 particle.main.stopAction，现在不走粒子系统，整个去掉

    public void SetPool(IObjectPool<PooledSwordSlash> pool) => this.pool = pool;

    public void OnSpawn(Vector3 postition , Quaternion quaternion, Animator animator)
    {
        
        //******changed******* 原来这里是 particle.Clear()/Play()，改为定位+激活+重置计时器（精灵由 SpriteRenderer 直接显示）
        transform.SetPositionAndRotation(postition,quaternion);
        this.animator = animator;
        gameObject.SetActive(true);
        //******changed******* 从头开始播：重置帧序号与帧计时，并显示第 0 帧
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        frameIndex = 0;
        frameTimer = 0f;
        if (spriteRenderer != null && frames != null && frames.Length > 0) spriteRenderer.sprite = frames[0];
        //******changed******* 存活时间优先按帧序列算（帧数 / 帧率），没配帧时退回 effectDuration
        timer = (frames != null && frames.Length > 0 && frameRate > 0f) ? frames.Length / frameRate : effectDuration;
        playing = true;
    }

    //******changed******* 计时结束就复位攻击状态并归还池，等价于原来的 OnParticleSystemStopped
    void Update()
    {
        if (!playing) return;
        //******changed******* 按 frameRate 逐帧切图，切到最后一帧就停住，等计时结束后统一收尾
        if (spriteRenderer != null && frames != null && frames.Length > 0 && frameRate > 0f)
        {
            frameTimer += Time.deltaTime;
            while (frameTimer >= 1f / frameRate && frameIndex < frames.Length - 1)
            {
                frameTimer -= 1f / frameRate;
                frameIndex++;
                spriteRenderer.sprite = frames[frameIndex];
            }
        }
        timer -= Time.deltaTime;
        if (timer > 0f) return;
        playing = false;
        if (animator != null) animator.SetBool("isAttacking", false);
        pool?.Release(this);
    }

    public void onDespawn()
    {
        
        //******changed******* 原来这里还会 particle.Stop(...)，现在只需要清播放标记并关掉自己
        playing = false;
        gameObject.SetActive(false);
    }
}
