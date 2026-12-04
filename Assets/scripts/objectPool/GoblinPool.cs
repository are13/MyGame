// using UnityEngine;
// using UnityEngine.Pool;


// public class GoblinPool : MonoBehaviour
// {

//     [SerializeField]
//     public GameObject goblinPrefab;
//     public IObjectPool<Goblin> pool;

//     void Awake()
//     {

//         pool = new ObjectPool<Goblin>(
//             //instantiate and set
//             () =>
//             {

//                 Goblin goblin = Instantiate(goblinPrefab).GetComponent<Goblin>();
//                 goblin.setPool(pool);
//                 goblin.gameObject.SetActive(false);
//                 return goblin;
//             },
//             //spawn
//             goblin => { },
//             //release
//             goblin =>
//             {
//                 goblin.onDespawn();
//             },
//             //destroy
//             goblin =>
//             {
//                 Destroy(goblin.gameObject, 5f);
//             },
//             //check if an object has been returned
//             true,
//             //default capacity
//             10   //max capacity = 10000
//         );
//     }

//     public Goblin GetGoblin(Vector3 pos, float hp = -1, float maxHp = -1)
//     {
//         var goblin = pool.Get();
//         goblin.onSpawn(pos, hp, maxHp);
//         return goblin;
//     }
// }