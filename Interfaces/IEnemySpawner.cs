using System;

public interface IEnemySpawner
{
    void StartNextWave();
    bool IsSpawning { get; }
    int MaxWaves {get;}
    event Action OnWaveStart;
    event Action OnWaveEnd;
    event Action OnAllWavesComplete;
}