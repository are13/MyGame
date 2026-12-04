

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class GameObjPoolManager : MonoBehaviour
{

    public SwordSlashPool swordSlashPool;
    readonly Dictionary<GameObject, IObjectPool<LivingEntity>> pools = new Dictionary<GameObject, IObjectPool<LivingEntity>>();
    GameObject entityContainer;

    public LivingEntity spawnLivingEntity(GameObject prefab, Vector3 position, int hp, int maxHp)
    {
        if (prefab == null)
        {
            Debug.LogError("prefab is null");
            return null;
        }

        if (!pools.TryGetValue(prefab, out var pool))
        {

            pool = createPool(prefab);
            pools[prefab] = pool;
        }

        var t = pool.Get();
        t.onSpawn(position, hp, maxHp);
        t.gameObject.SetActive(true);
        return t;

    }

    IObjectPool<LivingEntity> createPool(GameObject prefab)
    {

        IObjectPool<LivingEntity> pool = null;     
        pool = new ObjectPool<LivingEntity>(
            () =>
            {
                var go = Instantiate(prefab, entityContainer != null ? entityContainer.transform : transform);
                var e = go.GetComponent<LivingEntity>();
                if (e == null) { Debug.LogError($"{prefab.name} is not extended from LivingEntity"); Destroy(go); return null; }
                e.setPool(pool);
                go.SetActive(false);
                return e;
            },
            null,                     
            e => e.onDespawn(),    
            e => Destroy(e.gameObject),
            true,         
            8);
        return pool;
    }

}