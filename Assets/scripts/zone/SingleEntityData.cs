using System;
using UnityEngine;


[CreateAssetMenu(fileName = "SingleEntityData",menuName = "Game/SingleEntity")]
public class SingleEntityData : ScriptableObject
{

    public GameObject entity;
    public int maxAmount;
    public int minAmount;
    public float chance;
    public SpawnTime spawnTime;
}

[Serializable]
public enum SpawnTime
{

    LOAD, DURING, AFTER
}