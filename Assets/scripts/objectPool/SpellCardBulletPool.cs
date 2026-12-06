using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

/// <summary>
/// 符卡弹对象池：按 prefab 分别缓存一套池。
/// 对外的生成入口仍然是 GameManager.spawnSpellCardBullet，这里只负责"创建 / 复用 / 回收"。
/// 实例挂在 GameManager 下面（持久层），所以跨场景不会重复创建 prefab 副本。
/// </summary>
public class SpellCardBulletPool
{
    readonly Dictionary<GameObject, IObjectPool<SpellCardBullet>> pools = new Dictionary<GameObject, IObjectPool<SpellCardBullet>>();

    readonly Transform parent;
    Transform container;

    public SpellCardBulletPool(Transform parent)
    {
        this.parent = parent;
    }

    //********changed********* 取一发子弹并初始化（位置/朝向/速度/伤害都在这一层统一设好）
    public SpellCardBullet get(GameObject prefab, Vector3 position, float angle, LivingEntity owner, float speed, float damage, float lifeTime = -1f)
    {
        if (prefab == null)
        {
            Debug.LogError("SpellCardBulletPool: prefab is null");
            return null;
        }

        var bullet = getPool(prefab).Get();
        if (bullet == null) return null;

        bullet.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 0f, angle));
        bullet.init(owner, Maths.getDirection(angle), speed, damage, lifeTime);

        return bullet;
    }

    IObjectPool<SpellCardBullet> getPool(GameObject prefab)
    {
        if (pools.TryGetValue(prefab, out var pool)) return pool;

        pool = createPool(prefab);
        pools[prefab] = pool;

        return pool;
    }

    IObjectPool<SpellCardBullet> createPool(GameObject prefab)
    {
        // createFunc 里要用 pool 自己，先声明再赋值（和 SwordSlashPool / GameObjPoolManager 一样的写法）
        IObjectPool<SpellCardBullet> pool = null;

        pool = new ObjectPool<SpellCardBullet>(
            //create
            () =>
            {
                var go = Object.Instantiate(prefab, getContainer());
                var bullet = go.GetComponent<SpellCardBullet>();

                //********changed********* prefab 没挂脚本时报错并清掉空壳，Get() 会把 null 交给上层
                if (bullet == null)
                {
                    Debug.LogError($"SpellCardBulletPool: {prefab.name} 上没有挂 SpellCardBullet");
                    Object.Destroy(go);
                    return null;
                }

                bullet.setPool(pool);
                go.SetActive(false);

                return bullet;
            },
            //get：可能是 null（上面那个配错的情况），要判空
            bullet =>
            {
                if (bullet != null) bullet.gameObject.SetActive(true);
            },
            //release：清速度再隐藏，别让下一发带着上一发的惯性
            bullet =>
            {
                if (bullet == null) return;

                bullet.onDespawn();
                bullet.gameObject.SetActive(false);
            },
            //destroy
            bullet =>
            {
                if (bullet != null) Object.Destroy(bullet.gameObject);
            },
            //collectionCheck：同一发被重复 Release 会直接报错，尽早发现问题
            true,
            10,
            200);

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
