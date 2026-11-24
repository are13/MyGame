

using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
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

        Application.wantsToQuit += saveAll;
        savePath = Path.Combine(Application.persistentDataPath, saveDir);
    }

    void OnDestroy()
    {
        Application.wantsToQuit -= saveAll;
    }

    public bool saveAll() => saving(true);

    public bool saving(bool state)
    {

        if (GameManager.manager.player == null || isSaving) return false;
        GameManager.manager.dragManager.ReturnHeld();

        writeSave(constructSave());
        if(state) writeSave(constructCurrentState());
        return true;
    }

    public PlayingState constructCurrentState()
    {

        var temp = new PlayingState();
        temp.sceneName = SceneManager.GetActiveScene().name;
        var player = GameManager.manager.player;

        var p = new PlayerSavingData();
        p.currenHp = player.getHealth();
        p.maxHealth = player.getMaxHealth;
        var st = player.storer;
        ItemStack iStack;
        for (int i = 0; i < st.maxCount; i++)
        {
            iStack = st.getItem(i);
            if(iStack == null) continue;
            temp.player.items.Add(new containerSlotData(new StackData(iStack.item.id,iStack.amount),i));
            iStack = null;
             
        }
        temp.player = p;

        return temp;
    }

    public void writeSave(Isavable content)
    {

        try
        {
            
            if(!Directory.Exists(savePath)) Directory.CreateDirectory(savePath);

            string fullPath = Path.Combine(savePath,content.getFileName());
            File.WriteAllText(fullPath,content.getJson());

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
                if(stack == null) continue;
                arr.Add(new containerSlotData(new StackData(stack.item.id,stack.amount),i));
            }
            
            // temp.containers[chest.id] = arr;
            temp.containers.Set(chest.id,arr);
        }

        return temp;
    }
}

[Serializable]
public class SceneData : Isavable
{

    public string sceneName;
    public JsonDictionaryCodec.DictData<int, List<containerSlotData>> containers = new JsonDictionaryCodec.DictData<int, List<containerSlotData>>();
    // public Dictionary<int, List<String>> drops;
    public string getFileName() => sceneName + GameSaveManager.savePrefix;
    public string getJson() => JsonUtility.ToJson(this,true);
}

[Serializable]
public class containerSlotData
{
    
    public StackData stackData;
    public int idx;

    public containerSlotData(StackData id,int idx)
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

    public StackData(String id,int count)
    {
        
        itemId = id;
        amount = count;
    }
}

public class PlayingState : Isavable
{

    public string sceneName;
    public PlayerSavingData player = new PlayerSavingData();

    // public PlayingState(string sceneName, Vector2 pos)
    // {
    //     this.sceneName = sceneName;
    //     this.pos = pos;
    // }

    public string getFileName() => "PlayerState" + GameSaveManager.statePrefix;
    public string getJson() => JsonUtility.ToJson(this,true);
}

[Serializable]
public class PlayerSavingData
{

    public float maxHealth;
    public float currenHp;
    public int selected;
    public List<containerSlotData> items = new List<containerSlotData>();

}