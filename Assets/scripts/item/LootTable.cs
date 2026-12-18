
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LootData
{
    public itemLoadData item;
    public int maxAmount = 1;
    public int minAmount = 1;
    [Range(0,1)]
    public float chance = 1f;

}

[CreateAssetMenu(fileName = "LootTable",menuName = "Game/LootTable")]
public class LootTable : ScriptableObject
{
    
    public List<LootData> loots = new List<LootData>();
}