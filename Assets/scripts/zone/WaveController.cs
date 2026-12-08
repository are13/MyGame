using System.Collections.Generic;
using NUnit.Framework.Internal;
using UnityEngine;

public class WaveController
{

    public List<WaveSpawnData> waves = new List<WaveSpawnData>();

    public int totalWaves => waves.Count;

    public float process => (totalWaves != 0 || currentWave > 0) ? (float)(currentWave - 1) / totalWaves : 0;

    public int currentWave = 0;
    public int leftWaves => waves.Count - currentWave;

    public WaveController(List<WaveSpawnData> waves)
    {

        this.waves = waves;
    }

    public WaveSpawnData getNext()
    {

        if (currentWave >= totalWaves) return null;
        // Debug.Log($"new wave : {currentWave+1}");
        return waves[currentWave++];
    }

    public bool isEnd() => currentWave >= totalWaves;
}