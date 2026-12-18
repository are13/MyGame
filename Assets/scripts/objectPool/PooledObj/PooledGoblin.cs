
using UnityEngine;
using UnityEngine.Pool;

public class PooledGoblin : MonoBehaviour
{
    
    public IObjectPool<PooledGoblin> pool;
    Goblin goblin;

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
