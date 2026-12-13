using System.Collections.Generic;
using UnityEngine;

public class AudioDataInitializer : MonoBehaviour
{
    public const string resourcePath = "audio";
    public static Dictionary<string, AudioLoadData> read = new Dictionary<string, AudioLoadData>();

    static bool isLoaded;

    void Awake()
    {
        ensureLoaded();
    }

    public static void ensureLoaded()
    {
        if (isLoaded) return;
        isLoaded = true;

        read.Clear();

        AudioLoadData[] datas = Resources.LoadAll<AudioLoadData>(resourcePath);
        Debug.Log($"{datas.Length} audios loaded");

        if (datas.Length == 0)
        {
            Debug.LogWarning($"Audio Not Found");
            return;
        }

        foreach (AudioLoadData data in datas)
        {
            if (data == null) continue;

            if (string.IsNullOrEmpty(data.id))
            {
                Debug.LogError($"[Audio] {data.name} id is null", data);
                continue;
            }

            if (read.ContainsKey(data.id))
            {
                Debug.LogError($"[Audio] id {data.id} exists in the dictionary", data);
                continue;
            }

            if (data.clip == null) Debug.LogWarning($"[Audio] {data.id} has no clip", data);

            read.Add(data.id, data);
        }
    }

    public static AudioLoadData get(string id)
    {
        if (string.IsNullOrEmpty(id)) return null;

        ensureLoaded();
        return read.TryGetValue(id, out AudioLoadData data) ? data : null;
    }

    public static bool has(string id) => get(id) != null;

    public static int count
    {
        get { ensureLoaded(); return read.Count; }
    }

    [ContextMenu("Dump Loaded Audio Ids")]
    void dumpLoadedIds()
    {
        ensureLoaded();
        Debug.Log($"[Audio] {read.Count} tracks: {string.Join(", ", read.Keys)}");
    }
}
