using System.Collections.Generic;

public class WaveController
{

    public List<WaveSpawnData> waves = new List<WaveSpawnData>();

    public int totalWaves => waves.Count;

    public float process => totalWaves != 0 ? (float)currentWave / totalWaves : 0;

    public int currentWave = 0;
    public int leftWaves => waves.Count - currentWave;

    public WaveController(List<WaveSpawnData> waves)
    {

        this.waves = waves;
    }

    public WaveSpawnData getNext()
    {

        if (currentWave >= totalWaves) return null;
        return waves[currentWave++];
    }
}