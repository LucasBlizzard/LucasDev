using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawnSystem : PersistentSingleton<EnemySpawnSystem>, IEnemySpawner
{

    [Header("References")]
    [SerializeField] private SpawnAreasHolder spawnAreas;
    [SerializeField] public List<WaveData> waves;

    private int currentWaveIndex = -1;
    [SerializeField] public  List<GameObject> aliveEnemies = new();

    public bool IsSpawning { get; private set; }

    public int MaxWaves => 0;

    public event Action OnWaveStart;
    public event Action OnWaveEnd;
    public event Action OnAllWavesComplete;

    public void StartNextWave()
    {
        if(aliveEnemies.Count > 0) return;

        currentWaveIndex++;
        if (currentWaveIndex >= waves.Count)
        {
            OnAllWavesComplete?.Invoke();
            return;
        }

        WaveData wave = waves[currentWaveIndex];
        OnWaveStart?.Invoke();
        IsSpawning = true;

        StartCoroutine(RunWave(wave));
    }

    private IEnumerator RunWave(WaveData wave)
    {
        List<Coroutine> runningAreas = new();

        foreach (var area in wave.areas)
        {
            runningAreas.Add(StartCoroutine(SpawnAreaRoutine(area)));
        }

        foreach (var c in runningAreas)
            yield return c;

        // Wait until all spawned enemies die
        yield return new WaitUntil(() => aliveEnemies.Count == 0);

        IsSpawning = false;
        OnWaveEnd?.Invoke();

        // Removed auto-start of next wave
        // StartNextWave();
    }


    private IEnumerator SpawnAreaRoutine(SpawnAreaWave area)
    {
        foreach (var group in area.enemyGroups)
        {
            for (int i = 0; i < group.count; i++)
            {
                if(group.enemyType == PoolableObjects.GoblinBarrel)
                {
                    EnemyGoblinBarrelSpell.Instance.UseGoblinBarrelSpell(3,PoolableObjects.Enemy);
                }
                else
                {
                    
                    Transform point = spawnAreas.GetRandomPointInArea(area.areaIndex);
                    var go = ObjectPoolManager.Instance.SpawnFromPool(group.enemyType, point.position, Quaternion.identity);

                    var enemy = go.GetComponent<EnemyHolder>();

                    aliveEnemies.Add(enemy.gameObject);
                    enemy.IntializeEnemyHolder();
                    enemy.currentEnemy.enemyStateMachine.SwitchState(enemy.currentEnemy.enemyIdleState,enemy.currentEnemy);
                   // enemy.OnDeathNew += OnEnemyDeath;
                    

                }

                yield return new WaitForSeconds(group.interval);
            }
        }
    }

    // public void OnEnemyDeath(IDamageable dead)
    // {
    //     if (dead is EnemyCharacter e)
    //     {
    //         e.OnDeathNew -= OnEnemyDeath;
    //         aliveEnemies.Remove(e);
    //     }
    // }

    public void EnemyHolderDead(GameObject enemyHolder)
    {
        if(aliveEnemies.Contains(enemyHolder))
            aliveEnemies.Remove(enemyHolder);
    }
}
