using System;
using System.Collections;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WaypointPath waypointPath;
    [SerializeField] private WaveData[] waves;

    public int TotalWaves => waves != null ? waves.Length : 0;
    public bool IsSpawning => _isSpawning;

    public event Action<int> OnWaveStarted;
    public event Action<Enemy> OnEnemySpawned;
    public event Action OnAllWavesSpawned;

    private int _currentWaveIndex;
    private bool _isSpawning;

    private void Awake()
{
    if (LevelSession.SelectedLevel != null &&
        LevelSession.SelectedLevel.waves != null &&
        LevelSession.SelectedLevel.waves.Length > 0)
    {
        waves = LevelSession.SelectedLevel.waves;
    }
}

    public void StartNextWave()
    {
        if (_isSpawning || waves == null || _currentWaveIndex >= waves.Length)
            return;

        StartCoroutine(SpawnWaveRoutine(waves[_currentWaveIndex], _currentWaveIndex));
        _currentWaveIndex++;
    }

    private IEnumerator SpawnWaveRoutine(WaveData wave, int waveIndex)
    {
        _isSpawning = true;
        OnWaveStarted?.Invoke(waveIndex);

        if (wave != null && wave.groups != null)
        {
            foreach (WaveGroup group in wave.groups)
            {
                if (group.delayBeforeGroup > 0f)
                    yield return new WaitForSeconds(group.delayBeforeGroup);

                if (group.enemyData == null || group.enemyData.prefab == null)
                    continue;

                for (int i = 0; i < group.count; i++)
                {
                    SpawnEnemy(group.enemyData);

                    if (i < group.count - 1)
                        yield return new WaitForSeconds(group.spawnInterval);
                }
            }
        }

        if (wave != null && wave.waveClearBonus > 0 && EconomyManager.Instance != null)
        {
            EconomyManager.Instance.AddGold(wave.waveClearBonus);
        }

        _isSpawning = false;

        if (_currentWaveIndex >= waves.Length)
        {
            OnAllWavesSpawned?.Invoke();
        }
    }

    private void SpawnEnemy(EnemyData data)
    {
        Vector3 spawnPos = waypointPath != null ? waypointPath.GetWaypointPosition(0) : Vector3.zero;
        Enemy enemy = Instantiate(data.prefab, spawnPos, Quaternion.identity);
        enemy.Initialize(data, waypointPath);

        enemy.OnDeath += HandleEnemyDeath;
        OnEnemySpawned?.Invoke(enemy);
    }

    private void HandleEnemyDeath(Enemy enemy)
    {
        enemy.OnDeath -= HandleEnemyDeath;
        EconomyManager.Instance?.AddGold(enemy.Data.goldReward);
    }
}