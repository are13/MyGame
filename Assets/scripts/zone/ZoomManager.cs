using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ZoneManager : MonoBehaviour
{

    public static string path = "sprite/prefabs/";
    public Grid grid;
    public Tilemap ground;
    public Tilemap obstacles;

    public WaveController waveController;
    // public List<ScriptableObject> waveDatas;
    public List<GameObject> prePlaced;
    public List<GameObject> doors;
    public List<Vector3> startPoint;
    public BoxCollider2D box;
    public GameObject[] scales;
    Vector3Int minP, maxP;
    public int total;
    WaveSpawnData currentWave;
    float WaveGap = 3f;
    float WaveTimer;
    int left;
    bool isWaveFinished = true;
    bool isFinished = false;
    List<enemy> shouldKill = new List<enemy>(1);
    // public List<GameObject> lockedEntity;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Awake()
    {

    }

    void Start()
    {

        // print($"{grid == null}");
        // print($"{ground == null}");
        // print($"{obstacles == null}");

        left = total;
        minP = ground.WorldToCell(box.bounds.min);
        maxP = ground.WorldToCell(box.bounds.max);
        var cell = new Vector3Int(10, 10, 0);
        // print($"equals : {grid.WorldToCell(ground.GetCellCenterWorld(cell)) == cell}");
        startPoint = new List<Vector3> { new Vector2(0, -5), new Vector2(5, 0), new Vector2(0, 5), new Vector2(-5, 0) };

        waveController = new WaveController(new List<WaveSpawnData>(Resources.LoadAll<WaveSpawnData>("spawn/forest/common1/waves")));
    }

    // Update is called once per frame
    void Update()
    {
        // print($"player : {ground.WorldToCell(GameManager.manager.player.transform.position)}");

        // if (shouldKill.Count > 0)
        //     print($"monster : {ground.WorldToCell(shouldKill.First().transform.position)}");

    }

    void FixedUpdate()
    {

        if (!isFinished && isWaveFinished)
        {
            WaveTimer -= Time.deltaTime;
            if (WaveTimer <= 0)
            {
                moveNextWave();
                isWaveFinished = false;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isFinished && collision.gameObject.CompareTag("Player"))
        {

            EnterWay way;
            float detect = 3f;
            if (Mathf.Abs(box.bounds.min.x - collision.bounds.max.x) < detect) way = EnterWay.LEFT;
            else if (Mathf.Abs(box.bounds.max.x - collision.bounds.min.x) < detect) way = EnterWay.UP;
            else if (Mathf.Abs(box.bounds.min.y - collision.bounds.max.y) < detect) way = EnterWay.DOWN;
            else way = EnterWay.DOWN;



            collision.transform.position += startPoint[(int)way];
            print(way);

            for (int i = 0; i < prePlaced.Count; i++)
            {

                if (prePlaced[i] != null)
                {

                    prePlaced[i].SetActive(true);
                    prePlaced[i].GetComponent<LivingEntity>().onEntityDie.AddListener(UpdateProcess);
                }
            }
            foreach (GameObject door in doors)
            {

                door.SetActive(true);
            }

            moveNextWave();
        }
    }

    void spawnWave()
    {

        // moveNextWave();

        if (currentWave == null)
        {

            Debug.LogError("first wave is null");
            left = 0;
            // currentWave = waves.Count;
            UpdateProcess(null);
            return;
        }
        int count = 1;

        if (waveController.leftWaves <= 1) count = left;
        else count = UnityEngine.Random.Range(currentWave.minSpawn, currentWave.maxSpawn);

        List<Vector3Int> selected = new List<Vector3Int>();

        for (int i = 0; i < count + 10; i++)
        {
            if (selected.Count == count) break;

            var use = new Vector3Int();
            use.x = UnityEngine.Random.Range(minP.x, maxP.x);
            use.y = UnityEngine.Random.Range(minP.y, maxP.y);

            if (!selected.Exists(v => v.x == use.x && v.y == use.y) && AStarPathFinder.isValidCell(use, ground, obstacles))
            {

                selected.Add(use);
                // Instantiate(new GameObject(),ground.GetCellCenterWorld(use),Quaternion.identity);
            }
        }

        int spawned = selected.Count;
        while (spawned > 0)
        {
            int pos = 0;
            foreach (var data in currentWave.EntityData)
            {
                print($"pos:{selected[pos]}");

                int spawnCount = UnityEngine.Random.Range(data.minAmount, Mathf.Min(data.maxAmount, spawned));
                enemy e = (enemy)GameManager.manager.gameObjPoolManager.spawnLivingEntity(data.entity, grid.GetCellCenterWorld(selected[pos]), -1, -1);

                e.onEntityDie.AddListener(UpdateProcess);
                e.init(grid, ground, obstacles);
                pos++;
                spawned--;
            }
        }
        isWaveFinished = false;

    }

    void moveNextWave()
    {

        currentWave = waveController.getNext();
        spawnWave();
    }

    public void UpdateProcess(LivingEntity enemy)
    {

        left--;
        enemy?.onEntityDie.RemoveListener(UpdateProcess);
        if (left <= 0)
        {
            isWaveFinished = true;
            WaveTimer = WaveGap;

        }

        // print("die");
        if (waveController.process >= 1)
        {

            onFinishedZone();
        }
    }

    public void onFinishedZone()
    {

        isFinished = true;

        foreach (GameObject door in doors)
        {

            door.SetActive(false);
        }
    }

    public void onPlayerDie()
    {

        foreach (GameObject door in doors)
        {

            door.SetActive(false);
        }
    }
}

enum EnterWay
{
    UP = 0, RIGHT = 1, DOWN = 2, LEFT = 3
}