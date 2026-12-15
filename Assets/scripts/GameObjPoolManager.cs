

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class GameObjPoolManager : MonoBehaviour
{

    public SwordSlashPool swordSlashPool;
    // public BulletPool bullets;
    // public BulletPool bulletPool => bulletPool ??= new BulletPool(transform);
    readonly Dictionary<GameObject, IObjectPool<LivingEntity>> LivingEntityPools = new Dictionary<GameObject, IObjectPool<LivingEntity>>();
    readonly Dictionary<GameObject, IObjectPool<Bullet>> Bullets = new();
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

            pool = createLivingEntityPool(prefab);
            LivingEntityPools[prefab] = pool;
        }

        var t = pool.Get();
        t.onSpawn(position, hp, maxHp);
        t.gameObject.SetActive(true);
        return t;

    }

    IObjectPool<LivingEntity> createLivingEntityPool(GameObject prefab)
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
            e => { if (e != null) Destroy(e.gameObject); },
            true,
            80
            );
        return pool;
    }

    public Bullet spawnBullet(GameObject prefab, Vector3 position, float angle, LivingEntity owner, float speed = -1, float baseDamage = -1, float lifeTime = -1)
    {
        // if (prefab == null)
        // {
        //     Debug.LogError("prefab is null");
        //     return null;
        // }

        // if (!Bullets.TryGetValue(prefab, out var pool))
        // {

        //     pool = createBulletPool(prefab);
        //     Bullets[prefab] = pool;
        // }

        // var t = pool.Get();
        // t.setOwner(owner);
        // t.onSpawn(position, angle);
        // t.gameObject.SetActive(true);
        // return t;

        if (prefab == null)
        {
            Debug.LogError("BulletPool: prefab is null");
            return null;
        }

        var bullet = getPool(prefab).Get();
        if (bullet == null) return null;

        bullet.onSpawn(owner, position, angle, speed, baseDamage, lifeTime);

        return bullet;

    }

    IObjectPool<Bullet> createBulletPool(GameObject prefab)
    {

        // IObjectPool<Bullet> pool = null;
        // pool = new ObjectPool<Bullet>(
        //     () =>
        //     {
        //         var go = Instantiate(prefab, entityContainer != null ? entityContainer.transform : transform);
        //         var e = go.GetComponent<Bullet>();
        //         if (e == null) { Debug.LogError($"{prefab.name} is not extended from LivingEntity"); Destroy(go); return null; }
        //         e.setPool(pool);
        //         go.SetActive(false);
        //         return e;
        //     },
        //     null,
        //     e => e.onDespawn(),
        //     e => { if (e != null) Destroy(e.gameObject); },
        //     true,
        //     80
        //     );
        // return pool;

        IObjectPool<Bullet> pool = null;

        pool = new ObjectPool<Bullet>(
            //create
            () =>
            {
                var go = UnityEngine.Object.Instantiate(prefab, getContainer());
                var bullet = go.GetComponent<Bullet>();

                if (bullet == null)
                {
                    Debug.LogError($"{prefab.name} no Bullet Component.");
                    UnityEngine.Object.Destroy(go);
                    return null;
                }

                bullet.setPool(pool);
                go.SetActive(false);

                return bullet;
            },
            bullet =>
            {
                if (bullet != null) bullet.gameObject.SetActive(true);
            },
            bullet =>
            {
                if (bullet == null) return;

                bullet.onDespawn();
                bullet.gameObject.SetActive(false);
            },
            //destroy
            bullet =>
            {
                if (bullet != null) UnityEngine.Object.Destroy(bullet.gameObject);
            },
            true,
            10,
            200);

        return pool;
    }

    readonly Transform parent;
    Transform container;

    IObjectPool<Bullet> getPool(GameObject prefab)
    {
        if (Bullets.TryGetValue(prefab, out var pool)) return pool;

        pool = createBulletPool(prefab);
        Bullets[prefab] = pool;

        return pool;
    }

    Transform getContainer()
    {
        if (container != null) return container;

        var go = new GameObject("SpellCardBullets");
        go.transform.SetParent(parent, false);
        container = go.transform;

        return container;
    }

}