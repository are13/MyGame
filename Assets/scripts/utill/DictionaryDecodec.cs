using System;
using System.Collections.Generic;
using UnityEngine;

public static class JsonDictionaryCodec
{
    // 单条记录
    [Serializable]
    public class Entry<K, V>
    {
        public K key;
        public V value;
        public Entry() { }
        public Entry(K k, V v) { key = k; value = v; }
    }

    // 用 List 作为字典的中间载体
    [Serializable]
    public class DictData<K, V>
    {
        public List<Entry<K, V>> entries = new List<Entry<K, V>>();

        public V GetValue(K key) => entries.FindAll(v => v.key.Equals(key))[0].value;
        public void Set(K key, V value)
        {
            
            foreach (var entry in entries)
            {
                if (entry.key.Equals(key))
                {
                    entry.value = value;
                    return;
                }
            }
            entries.Add(new Entry<K, V>(key,value));
        }
    }

    // 字典 -> JSON
    public static string ToJson<K, V>(Dictionary<K, V> dict, bool pretty = true)
    {
        var data = new DictData<K, V>();
        if (dict != null)
            foreach (var kv in dict)
                data.entries.Add(new Entry<K, V>(kv.Key, kv.Value));
        return JsonUtility.ToJson(data, pretty);
    }

    // JSON -> 字典
    public static Dictionary<K, V> FromJson<K, V>(string json)
    {
        var data = JsonUtility.FromJson<DictData<K, V>>(json);
        var dict = new Dictionary<K, V>();
        if (data?.entries != null)
            foreach (var e in data.entries)
                dict[e.key] = e.value;
        return dict;
    }
}