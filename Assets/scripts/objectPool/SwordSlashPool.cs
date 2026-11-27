

using UnityEngine;
using UnityEngine.Pool;

public class SwordSlashPool : MonoBehaviour
{
    
    [SerializeField]
    public GameObject slashPrefab;
    public IObjectPool<PooledSwordSlash> pool;

    void Awake()
    {
        
        pool = new ObjectPool<PooledSwordSlash>(
            //instantiate and set
            () =>
            {
                
                PooledSwordSlash slashObj = Instantiate(slashPrefab).GetComponent<PooledSwordSlash>();
                slashObj.SetPool(pool);
                slashObj.gameObject.SetActive(false);
                return slashObj;
            },
            //spawn
            slash => {},
            //release
            slash =>
            {
                slash.onDespawn();
            },
            //destroy
            slash =>
            {
                Destroy(slash.gameObject);
            },
            //check if an object has been returned
            true,
            //default capacity
            10
            //max capacity = 10000
        );
    }

    public PooledSwordSlash GetSlash(Vector3 pos , Quaternion rotation, Animator animator)
    {
        var slash = pool.Get();
        slash.OnSpawn(pos,rotation,animator);
        return slash;
    }
}