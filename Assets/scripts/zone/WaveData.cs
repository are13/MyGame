using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WaveData",menuName = "Game/WaveData")]
public class WaveSpawnData : ScriptableObject
{
    
    public List<SingleEntityData> EntityData;
    public int maxSpawn;
    public int minSpawn;

}