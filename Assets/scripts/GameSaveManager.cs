

using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class GameSaveManager : MonoBehaviour
{

    public static string saveDir = "saves";
    public static string savePrefix = ".sce";
    public static string statePrefix = ".st";

    public static string version = "1.0";
    public string savePath;

    bool isSaving = false;
    void Awake()
    {

        Application.wantsToQuit += saving;
        savePath = Path.Combine(Application.persistentDataPath, saveDir);
    }

    void OnDestroy()
    {
        Application.wantsToQuit -= saving;
    }

    // public bool saveAll() => saving(true);

    public bool saving()
    {

        if (GameManager.manager.player == null || isSaving || SceneManager.GetActiveScene().name == "MainMenu") return false;
        GameManager.manager.dragManager.ReturnHeld();

        writeSave(constructSave());
        writeSave(constructCurrentState());
        return true;
    }

    public void loadingScene(string toLoad)
    {
        var temp = new SceneData();
        temp.sceneName = toLoad;
        var scene = loadSave(temp);

        foreach (var obj in FindObjectsByType<ChestEntity>(FindObjectsSortMode.None))
        {

            var st = obj.GetItemStorer;
            if(!scene.containers.ContainsKey(obj.id)) continue; 
            foreach (var item in scene.containers[obj.id])
            {
                st.setItem(item.idx, new ItemStack(ItemDataInitializer.read[item.stackData.itemId], item.stackData.amount));
            }
        }
    }

    public PlayingState loadingState()
    {
        if (GameManager.manager.player == null || isSaving) return null;

        Player player = GameManager.manager.player;
        var data = loadSave(new PlayingState());

        player.setMaxHealth(data.player.maxHealth);

        return data;
    }

    public PlayingState constructCurrentState()
    {

        var temp = new PlayingState();
        temp.sceneName = SceneManager.GetActiveScene().name;
        var player = GameManager.manager.player;

        var p = new PlayerSavingData();
        p.currenHp = player.getHealth();
        p.maxHealth = player.getMaxHealth;
        p.power = player.getCurrentPower;
        p.maxPower = player.maxPower;
        p.position = player.transform.position;
        var st = player.storer;
        ItemStack iStack;
        for (int i = 0; i < st.maxCount; i++)
        {
            iStack = st.getItem(i);
            if (iStack == null) continue;
            p.items.Add(new containerSlotData(new StackData(iStack.item.id, iStack.amount), i));
            iStack = null;

        }
        temp.player = p;

        return temp;
    }

    public T loadSave<T>(T content) where T : Isavable
    {
        try
        {

            if (!Directory.Exists(savePath)) Directory.CreateDirectory(savePath);
            string fullPath = Path.Combine(savePath, content.getFileName());
            if(!File.Exists(fullPath)) return default(T);
            return JsonUtility.FromJson<T>(File.ReadAllText(fullPath));

        }
        catch (IOException e)
        {

            
            throw;
        }
    }

    public void writeSave(Isavable content)
    {

        try
        {

            if (!Directory.Exists(savePath)) Directory.CreateDirectory(savePath);

            string fullPath = Path.Combine(savePath, content.getFileName());
            File.WriteAllText(fullPath, content.getJson());

        }
        catch (IOException e)
        {


            throw;
        }
    }

    public SceneData constructSave()
    {

        var activeScene = SceneManager.GetActiveScene().name;
        var temp = new SceneData();
        temp.sceneName = activeScene;

        foreach (var chest in FindObjectsByType<ChestEntity>(FindObjectsSortMode.None))
        {

            var arr = new List<containerSlotData>();
            var storer = chest.GetItemStorer;
            for (int i = 0; i < storer.maxCount; i++)
            {
                var stack = storer.getItem(i);
                if (stack == null) continue;
                arr.Add(new containerSlotData(new StackData(stack.item.id, stack.amount), i));
            }

            // temp.containers[chest.id] = arr;
            temp.containers[chest.id] = arr;
        }

        return temp;
    }

}

[Serializable]
public class ContainerEntryData
{
    public int chestId;
    public List<containerSlotData> slots = new List<containerSlotData>();
    public ContainerEntryData() { }
    public ContainerEntryData(int id, List<containerSlotData> data)
    {
        chestId = id;
        slots = data ?? new List<containerSlotData>();
    }
}

[Serializable]
public class ContainerEntryList
{
    public List<ContainerEntryData> chests = new List<ContainerEntryData>();
}

[Serializable]
public class SceneData : Isavable, ISerializationCallbackReceiver
{

    public string sceneName;
    [NonSerialized]
    public Dictionary<int, List<containerSlotData>> containers = new Dictionary<int, List<containerSlotData>>();
    public ContainerEntryList containerEntries = new ContainerEntryList();

    public string getFileName() => sceneName + GameSaveManager.savePrefix;
    public void OnBeforeSerialize() => syncToEntries();
    public void OnAfterDeserialize() => syncFromEntries();

    public string getJson()
    {
        syncToEntries();
        return JsonUtility.ToJson(this, true);
    }
    void syncToEntries()
    {
        if (containerEntries == null) containerEntries = new ContainerEntryList();
        if (containers == null) containers = new Dictionary<int, List<containerSlotData>>();

        containerEntries.chests.Clear();
        foreach (var key in containers.Keys)
        {
            containerEntries.chests.Add(new ContainerEntryData(key, containers[key]));
        }
        // containerEntries.entries.Add(new ContainerEntryData(114,new List<containerSlotData>{new containerSlotData(new StackData("test",114),114)}));

    }

    void syncFromEntries()
    {
        if (containers == null) containers = new Dictionary<int, List<containerSlotData>>();

        containers.Clear();
        if (containerEntries == null || containerEntries.chests == null) return;

        foreach (var entry in containerEntries.chests)
        {
            if (entry == null) continue;
            containers.Add(entry.chestId, entry.slots);
        }
    }
}

[Serializable]
public class containerSlotData
{

    public StackData stackData;
    public int idx;
    public containerSlotData() { }

    public containerSlotData(StackData id, int idx)
    {

        stackData = id;
        this.idx = idx;
    }
}

[Serializable]
public class StackData
{

    public String itemId;
    public int amount = 1;
    public StackData() { }

    public StackData(String id, int count)
    {

        itemId = id;
        amount = count;
    }
}

public class PlayingState : Isavable
{

    public string sceneName;
    public PlayerSavingData player = new PlayerSavingData();

    public string getFileName() => "PlayerState" + GameSaveManager.statePrefix;
    public string getJson() => JsonUtility.ToJson(this, true);
}

[Serializable]
public class PlayerSavingData
{

    public float maxHealth;
    public float currenHp;
    public float power;
    public float maxPower;
    public Vector3 position;
    public List<containerSlotData> items = new List<containerSlotData>();

}