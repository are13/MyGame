


using UnityEngine;
using UnityEngine.Pool;

public class PooledSwordSlash : MonoBehaviour
{
    
    public IObjectPool<PooledSwordSlash> pool;
    public float effectDuration = 0.2f;
    float timer;
    bool playing;


    public void SetPool(IObjectPool<PooledSwordSlash> pool) => this.pool = pool;

    public void OnSpawn(Vector3 postition , Quaternion quaternion)
    {
        
        transform.SetPositionAndRotation(postition,quaternion);
        gameObject.SetActive(true);
        timer = effectDuration;
        playing = true;
    }

    void Update()
    {
        if (!playing) return;
        timer -= Time.deltaTime;
        if (timer > 0f) return;
        playing = false;
        pool?.Release(this);
    }

    public void onDespawn()
    {
        
        playing = false;
        gameObject.SetActive(false);
    }
}
