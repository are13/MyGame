using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ZoneManager : MonoBehaviour
{

    public static string waveResources = "spawn/forest/common1/";
    public WaveSpawnData[] waveDatas;
    public Grid grid;
    public Tilemap ground;
    public Tilemap obstacles;

    public WaveController waveController;
    // public List<ScriptableObject> waveDatas;
    public List<GameObject> prePlaced;
    public List<GameObject> doors;
    public List<Vector3> startPoint;
    public List<GameObject> unlockOnFinish;
    public BoxCollider2D box;
    public GameObject[] scales;
    public float offset = 2.5f;

    [Header("Music")]
    public AudioLoadData battleMusic;
    bool isBattleMusicPlaying; 

    Vector3Int minP, maxP;
    // public int total;
    WaveSpawnData currentWave;
    float WaveGap = 3f;
    float WaveTimer;
    // int left;
    bool isWaveFinished = false;
    bool isFinished = false;
    List<enemy> shouldKill = new List<enemy>(1);
    // public List<GameObject> lockedEntity;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Awake()
    {

    }

    void Start()
    {

        // left = total;
        minP = ground.WorldToCell(box.bounds.min);
        maxP = ground.WorldToCell(box.bounds.max);
        startPoint = new List<Vector3> { new Vector2(0, -offset), new Vector2(offset, 0), new Vector2(0, offset), new Vector2(-offset, 0) };

        waveController = new WaveController(new List<WaveSpawnData>(waveDatas));
        foreach (var door in doors) door.gameObject.SetActive(false);

        // total += prePlaced.Count;
    }

    void Update()
    {
        // print($"player : {ground.WorldToCell(GameManager.manager.player.transform.position)}");

        // if (shouldKill.Count > 0)
        //     print($"monster : {ground.WorldToCell(shouldKill.First().transform.position)}");

        // print($"left : {left}");
    }

    void FixedUpdate()
    {

        if (!isFinished && isWaveFinished)
        {
            WaveTimer -= Time.deltaTime;
            if (WaveTimer <= 0)
            {
                isWaveFinished = false;
                moveNextWave();
            }
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isFinished && collision.gameObject.CompareTag("Player"))
        {

            EnterWay way;
            float detect = 3f;
            if (Mathf.Abs(box.bounds.min.x - collision.bounds.max.x) < detect) way = EnterWay.RIGHT;
            else if (Mathf.Abs(box.bounds.max.x - collision.bounds.min.x) < detect) way = EnterWay.LEFT;
            else if (Mathf.Abs(box.bounds.min.y - collision.bounds.max.y) < detect) way = EnterWay.DOWN;
            else way = EnterWay.UP;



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

            beginBattleMusic();                       

            moveNextWave();
        }
    }

    void beginBattleMusic()
    {
        if (isBattleMusicPlaying || battleMusic == null) return;

        isBattleMusicPlaying = true;
        GameManager.manager.musicManager.request(this, battleMusic);
    }

    void endBattleMusic()
    {
        if (!isBattleMusicPlaying) return;

        isBattleMusicPlaying = false;
        GameManager.manager.musicManager.release(this);
    }

    void spawnWave()
    {

        // moveNextWave();

        if (currentWave == null)
        {

            Debug.LogError("first wave is null");
            // left = 0;
            // currentWave = waves.Count;
            UpdateProcess(null);
            return;
        }
        int count = UnityEngine.Random.Range(currentWave.minSpawn, currentWave.maxSpawn);

        print($"the wave : {count}");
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
        int pos = 0;
        while (spawned > 0)
        {
            foreach (var data in currentWave.EntityData)
            {
                // print($"pos:{selected[pos]}");

                int spawnCount = UnityEngine.Random.Range(data.minAmount, Mathf.Min(data.maxAmount, spawned));
                enemy e = (enemy)GameManager.manager.gameObjPoolManager.spawnLivingEntity(data.entity, grid.GetCellCenterWorld(selected[pos % selected.Count]), -1, -1);
                if (e != null)
                {
                    e.onEntityDie.AddListener(UpdateProcess);
                    e.init(grid, ground, obstacles);
                    shouldKill.Add(e);
                }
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

        enemy?.onEntityDie.RemoveListener(UpdateProcess);

        if (enemy is enemy enemy1)
        {
            // left--;
            shouldKill.Remove(enemy1);
        }
        // print($"left : {left} ; shouldKill : {shouldKill.Count}");
        if (shouldKill.Count <= 0)
        {
            isWaveFinished = true;
            WaveTimer = WaveGap;

        }

        // print("die");
        if (isWaveFinished && waveController.isEnd())
        {

            onFinishedZone();
        }
    }

    public void onFinishedZone()
    {

        endBattleMusic();                               //********changed********* 清完怪 → 回落场景曲

        isFinished = true;

        foreach (GameObject door in doors)
        {

            door.SetActive(false);
        }

        foreach (var chest in unlockOnFinish)
        {
            chest.SetActive(true);
        }
    }

    public void onPlayerDie()
    {

        endBattleMusic();                               //********changed********* 玩家死了别一直放战斗曲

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