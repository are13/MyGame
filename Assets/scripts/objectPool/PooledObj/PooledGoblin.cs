
using UnityEngine;
using UnityEngine.Pool;

public class PooledGoblin : MonoBehaviour
{
    
    public IObjectPool<PooledGoblin> pool;
    Goblin goblin;

    //******changed******* 原来的 Awake 只是配 particle.main.stopAction，现在不走粒子系统，整个去掉

    public void SetPool(IObjectPool<PooledGoblin> pool) => this.pool = pool;

    public void OnSpawn(Vector3 postition , Quaternion quaternion)
    {
        transform.SetPositionAndRotation(postition,quaternion);
        gameObject.SetActive(true);
    }

    void Update()
    {
        
    }

    public void onDespawn()
    {
        
        //******changed******* 原来这里还会 particle.Stop(...)，现在只需要清播放标记并关掉自己
        // playing = false;
        gameObject.SetActive(false);
    }
}
