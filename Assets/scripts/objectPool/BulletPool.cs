// using System;
// using System.Collections.Generic;
// using UnityEngine;
// using UnityEngine.Pool;

// public class BulletPool
// {
//     readonly Dictionary<GameObject, IObjectPool<Bullet>> pools = new();

//     readonly Transform parent;
//     Transform container;

//     public BulletPool(Transform parent)
//     {
//         this.parent = parent;
//     }

//     public Bullet get(GameObject prefab, Vector3 position, float angle, LivingEntity owner, float speed, float damage, float lifeTime = -1f)
//     {
//         if (prefab == null)
//         {
//             Debug.LogError("BulletPool: prefab is null");
//             return null;
//         }

//         var bullet = getPool(prefab).Get();
//         if (bullet == null) return null;

//         bullet.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 0f, angle));
//         bullet.init(owner, Maths.getDirection(angle), speed, damage, lifeTime);

//         return bullet;
//     }

//     IObjectPool<Bullet> getPool(GameObject prefab)
//     {
//         if (pools.TryGetValue(prefab, out var pool)) return pool;

//         pool = createPool(prefab);
//         pools[prefab] = pool;

//         return pool;
//     }

//     IObjectPool<Bullet> createPool(GameObject prefab)
//     {
//         // createFunc 里要用 pool 自己，先声明再赋值（和 SwordSlashPool / GameObjPoolManager 一样的写法）
//         IObjectPool<Bullet> pool = null;

//         pool = new ObjectPool<Bullet>(
//             //create
//             () =>
//             {
//                 var go = UnityEngine.Object.Instantiate(prefab, getContainer());
//                 var bullet = go.GetComponent<Bullet>();

//                 //********changed********* prefab 没挂脚本时报错并清掉空壳，Get() 会把 null 交给上层
//                 if (bullet == null)
//                 {
//                     Debug.LogError($"{prefab.name} no Bullet Component.");
//                     UnityEngine.Object.Destroy(go);
//                     return null;
//                 }

//                 bullet.setPool(pool);
//                 go.SetActive(false);

//                 return bullet;
//             },
//             //get：可能是 null（上面那个配错的情况），要判空
//             bullet =>
//             {
//                 if (bullet != null) bullet.gameObject.SetActive(true);
//             },
//             //release：清速度再隐藏，别让下一发带着上一发的惯性
//             bullet =>
//             {
//                 if (bullet == null) return;

//                 bullet.onDespawn();
//                 bullet.gameObject.SetActive(false);
//             },
//             //destroy
//             bullet =>
//             {
//                 if (bullet != null) UnityEngine.Object.Destroy(bullet.gameObject);
//             },
//             //collectionCheck：同一发被重复 Release 会直接报错，尽早发现问题
//             true,
//             10,
//             200);

//         return pool;
//     }

//     Transform getContainer()
//     {
//         if (container != null) return container;

//         var go = new GameObject("SpellCardBullets");
//         go.transform.SetParent(parent, false);
//         container = go.transform;

//         return container;
//     }
// }
