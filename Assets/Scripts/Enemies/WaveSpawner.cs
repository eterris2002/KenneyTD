using System;
using System.Collections;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    [SerializeField] private WaypointPath path;
    [SerializeField] private WaveData[] waves;
    [SerializeField] private bool autoStartFirstWave = true;

    public event Action<int> OnWaveStarted;
    public event Action<Enemy> OnEnemySpawned;
    public event Action OnAllWavesSpawned;

    public int TotalWaves => waves != null ? waves.Length : 0;
    public bool IsSpawning => _isSpawning;

    private int _currentWaveIndex;
    private bool _isSpawning;

    private void Start()
    {
        if (autoStartFirstWave && waves.Length > 0)
        {
            StartNextWave();
        }
    }

    public void StartNextWave()
    {
        if (_isSpawning || _currentWaveIndex >= waves.Length) return;
        StartCoroutine(SpawnWaveRoutine(waves[_currentWaveIndex], _currentWaveIndex));
        _currentWaveIndex++;
    }

    private IEnumerator SpawnWaveRoutine(WaveData wave, int waveIndex)
    {
        _isSpawning = true;
        OnWaveStarted?.Invoke(waveIndex);

        foreach (WaveData.SpawnGroup group in wave.groups)
        {
            for (int i = 0; i < group.count; i++)
            {
                SpawnEnemy(group.enemy);
                yield return new WaitForSeconds(group.spawnInterval);
            }

            if (group.delayAfterGroup > 0f)
            {
                yield return new WaitForSeconds(group.delayAfterGroup);
            }
        }

        _isSpawning = false;

        if (_currentWaveIndex >= waves.Length)
        {
            OnAllWavesSpawned?.Invoke();
        }
    }

    private void SpawnEnemy(EnemyData data)
    {
        if (data == null || data.prefab == null) return;

        Enemy enemy = Instantiate(data.prefab, path.GetWaypointPosition(0), Quaternion.identity);
        enemy.Initialize(data, path);
        enemy.OnReachedEnd += e => Debug.Log($"{e.Data.enemyName} leaked! (-{e.Data.lifePenalty} lives)");
        OnEnemySpawned?.Invoke(enemy);
    }
}