using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{

    public static GameManager manager;
    public int CELL_SIZE = 3;

    public GameObject playerInfo;

    [Header("Menu")]
    public Button play;
    public Button settings;

    [Header("Events")]
    public UnityEvent onGameFrozen;
    public UnityEvent onGameResume;

    [Header("Transition")]
    public Image fading;
    public float transitionTime = 0.5f;

    [Header("Managers")]
    public Prompt promptManager;
    public DialogManager dialogManager;
    public ContainerManager containerManager;
    public DragManager dragManager;
    public ItemEntityManager itemEntityManager;
    public GameSaveManager gameSaveManager;
    public GameObjPoolManager gameObjPoolManager;
    public GameSettingsManager gameSettingsManager;
    public MusicManager musicManager;
    public GameItemInfoManager gameItemInfoManager;

    // public GameObject frozenUI;

    [Header("Player Instance")]
    public PlayerObj playerObj;
    public Player player;

    public bool isFrozen;
    public bool isTranforming = false;
    // public Dictionary<GameObject,IAttackAble>

    public GameObject over;

    void Awake()
    {

        if (manager == null)
        {
            manager = this;
            // Debug.Log($"[GM] name={name}, scene={gameObject.scene.name}, parent={(transform.parent != null ? transform.parent.name : "NULL")}, activeScene={SceneManager.GetActiveScene().name}");
            DontDestroyOnLoad(gameObject);
        }
        else if (manager != this)
        {

            Destroy(gameObject);
        }

        if (fading != null)
        {
            var temp = fading.color;
            temp.a = 0;
            fading.color = temp;
        }

        dialogManager?.resetBgs();
    }

    public void shouldFrozen(bool isShowFrozenUI = false)
    {
        onGameFrozen?.Invoke();
        musicManager.duck(0.5f);
        if (isShowFrozenUI) gameSettingsManager.showFrame();
        isFrozen = true;
        print($"is frozen : {isFrozen}");
        StartCoroutine(Fade(0, 0.5f, true));
    }

    public void shouldResume()
    {
        onGameResume?.Invoke();
        musicManager.unduck();
        isFrozen = false;

        StartCoroutine(Fade(0.5f, 0, true));
        gameSettingsManager.closeFrame();
    }

    public void transformScene(String name, string point, bool isFirstIn = false)
    {

        if (isTranforming)
        {
            return;
        }
        isTranforming = true;
        StartCoroutine(FadeAndLoad(name, point, isFirstIn));

        // saveCurrentScene()
    }

    private IEnumerator FadeAndLoad(string name, string point, bool isFirstIn)
    {

        yield return StartCoroutine(Fade(0f, 1f));

        gameSaveManager.saving();

        AsyncOperation loading = SceneManager.LoadSceneAsync(name);

        while (!loading.isDone)
        {

            yield return null;
        }

        yield return null;

        while (!loading.isDone)
        {

            yield return null;
        }

        yield return null;
        var state = gameSaveManager.loadingState();
        name = state?.sceneName;


        foreach (var obj in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (point == null) break;
            // print(obj.name);
            if (obj.name.Equals(point))
            {

                // print("found");
                player.transform.position = obj.transform.position;
                break;
            }
        }
        gameSaveManager.loadingScene(name);

        if (isFirstIn)
        {
            playerObj.gameObject.SetActive(true);
            playerObj.starts(true);
        }
        yield return StartCoroutine(Fade(1f, 0f));
        isTranforming = false;
    }

    private IEnumerator Fade(float from, float to, bool isForced = false)
    {

        float timer = 0f;
        var temp = fading.color;

        if (!isForced)
        {
            while (timer < transitionTime)
            {

                timer += Time.unscaledDeltaTime;
                temp.a = Mathf.Lerp(from, to, timer / transitionTime);
                fading.color = temp;
                yield return null;
            }
        }
        temp.a = to;
        fading.color = temp;

        if(to <= 0.05f && SceneManager.GetActiveScene().name == "MainMenu") showMenuOpts(true);
    }

    void showMenuOpts(bool isShow)
    {
        play.gameObject.SetActive(isShow);
        settings.gameObject.SetActive(isShow);
    }

    //the prefab is used for creating itemEntity and storing stack info.
    public ItemStack spawnItem(LootData loot, Vector2 pos, bool isDrop = true)
    {
        // print($"passed {pos}");
        if (loot == null || loot.item == null) return null;
        var chanceGet = UnityEngine.Random.Range(0f, 1f);
        print("to here");
        if (chanceGet <= loot.chance)
        {

            var amount = UnityEngine.Random.Range(loot.minAmount, loot.maxAmount);
            GameObject temp = null;

            if (isDrop) temp = Instantiate<GameObject>(loot.item.preFab, pos, Quaternion.identity);
            var stack = new ItemStack(ItemDataInitializer.read[loot.item.id], amount);

            if (temp != null)
            {
                temp?.GetComponent<ItemData>().create(stack);
                itemEntityManager.addNewItemEntity(new ItemEntity(temp, pos));
            }
            return stack;
        }

        return null;
    }

    public void pickItem(GameObject loot)
    {


    }

    public Bullet spawnBullet(GameObject prefab, Vector3 position, float angle, LivingEntity owner, float speed = -1, float damage = -1, float lifeTime = -1f)
    {


        return gameObjPoolManager.spawnBullet(prefab, position, angle, owner, speed, damage, lifeTime);
    }

    public void onGamePlay()
    {

        transformScene("KosuzuHome", "p1", true);
        showMenuOpts(false);
    }

    public void onSettings()
    {

        gameSettingsManager.showFrame();
    }

    public void onGameInQuit()
    {

        gameSettingsManager.closeFrame();
        transformScene("MainMenu", "");
        playerObj.starts(false);
        playerObj.gameObject.SetActive(false);
        over.SetActive(false);
    }

    public void onPlayerDie()
    {
        shouldFrozen();
        over.SetActive(true);

    }

    public void showPlayerInfo(bool isShow)
    {
        
        playerInfo.SetActive(isShow);
        if(isShow) shouldFrozen();
        else shouldResume();
    }

    public void onPlayerRespawn()
    {
        
        playerObj.respawn();
        transformScene("KosuzuHome","p1");
        over.SetActive(false);
        shouldResume();
    }
}
