

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class GameObjPoolManager : MonoBehaviour
{

    public SwordSlashPool swordSlashPool;
    SpellCardBulletPool spellCardBullets;
    public SpellCardBulletPool spellCardBulletPool => spellCardBullets ??= new SpellCardBulletPool(transform);
    readonly Dictionary<GameObject, IObjectPool<LivingEntity>> LivingEntityPools = new Dictionary<GameObject, IObjectPool<LivingEntity>>();
    GameObject entityContainer;

    public LivingEntity spawnLivingEntity(GameObject prefab, Vector3 position, int hp, int maxHp)
    {
        if (prefab == null)
        {
            Debug.LogError("prefab is null");
            return null;
        }

        if (!LivingEntityPools.TryGetValue(prefab, out var pool))
        {

            pool = createPool(prefab);
            LivingEntityPools[prefab] = pool;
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
            e => {if(e != null) Destroy(e.gameObject);},
            true,         
            8);
        return pool;
    }

}