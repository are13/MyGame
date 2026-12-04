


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

    //******changed******* 原来的 Awake 只是配 particle.main.stopAction，现在不走粒子系统，整个去掉

    public void SetPool(IObjectPool<PooledSwordSlash> pool) => this.pool = pool;

    public void OnSpawn(Vector3 postition , Quaternion quaternion, Animator animator)
    {
        
        //******changed******* 原来这里是 particle.Clear()/Play()，改为定位+激活+重置计时器（精灵由 SpriteRenderer 直接显示）
        transform.SetPositionAndRotation(postition,quaternion);
        this.animator = animator;
        gameObject.SetActive(true);
        timer = effectDuration;
        playing = true;
    }

    //******changed******* 新增：计时结束就复位攻击状态并归还池，等价于原来的 OnParticleSystemStopped
    void Update()
    {
        if (!playing) return;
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
