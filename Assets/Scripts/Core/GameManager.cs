using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Settings")]
    [SerializeField] private int startingLives = 20;
    [SerializeField] private WaveSpawner waveSpawner;

    public int CurrentLives { get; private set; }
    public int CurrentWave { get; private set; }
    public int TotalWaves => waveSpawner != null ? waveSpawner.TotalWaves : 0;
    public bool IsGameOver { get; private set; }
    public float GameSpeed { get; private set; } = 1f;

    public event Action<int> OnLivesChanged;
    public event Action<int, int> OnWaveChanged;
    public event Action<bool> OnGameOver; // true = victory, false = defeat

    private int _aliveEnemies;
    private bool _allWavesSpawned;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        if (LevelSession.SelectedLevel != null)
        {
            startingLives = LevelSession.SelectedLevel.startingLives;
        }
        CurrentLives = startingLives;
        Time.timeScale = 1f;
    }

    private void OnEnable()
    {
        if (waveSpawner == null) return;
        waveSpawner.OnWaveStarted += HandleWaveStarted;
        waveSpawner.OnEnemySpawned += HandleEnemySpawned;
        waveSpawner.OnAllWavesSpawned += HandleAllWavesSpawned;
    }

    private void OnDisable()
    {
        if (waveSpawner == null) return;
        waveSpawner.OnWaveStarted -= HandleWaveStarted;
        waveSpawner.OnEnemySpawned -= HandleEnemySpawned;
        waveSpawner.OnAllWavesSpawned -= HandleAllWavesSpawned;
    }

    private void HandleWaveStarted(int waveIndex)
    {
        CurrentWave = waveIndex + 1;
        OnWaveChanged?.Invoke(CurrentWave, TotalWaves);
    }

    private void HandleEnemySpawned(Enemy enemy)
    {
        _aliveEnemies++;
        enemy.OnDeath += HandleEnemyRemoved;
        enemy.OnReachedEnd += HandleEnemyLeaked;
    }

    private void HandleEnemyRemoved(Enemy enemy)
    {
        UnsubscribeEnemy(enemy);
        _aliveEnemies = Mathf.Max(0, _aliveEnemies - 1);
        CheckVictory();
    }

    private void HandleEnemyLeaked(Enemy enemy)
    {
        UnsubscribeEnemy(enemy);
        _aliveEnemies = Mathf.Max(0, _aliveEnemies - 1);

        if (IsGameOver) return;

        CurrentLives = Mathf.Max(0, CurrentLives - enemy.Data.lifePenalty);
        OnLivesChanged?.Invoke(CurrentLives);

        if (CurrentLives <= 0)
        {
            EndGame(victory: false);
        }
        else
        {
            CheckVictory();
        }
    }

    private void UnsubscribeEnemy(Enemy enemy)
    {
        enemy.OnDeath -= HandleEnemyRemoved;
        enemy.OnReachedEnd -= HandleEnemyLeaked;
    }

    private void HandleAllWavesSpawned()
    {
        _allWavesSpawned = true;
        CheckVictory();
    }

    private void CheckVictory()
    {
        if (!IsGameOver && _allWavesSpawned && _aliveEnemies <= 0 && CurrentLives > 0)
        {
            EndGame(victory: true);
        }
    }

    private void EndGame(bool victory)
    {
        IsGameOver = true;
        Time.timeScale = 0f;
        OnGameOver?.Invoke(victory);
        if (victory && LevelSession.SelectedLevel != null)
        {
            LevelSession.MarkCompleted(LevelSession.SelectedLevel);
        }
    }

    public void ToggleGameSpeed()
    {
        if (IsGameOver) return;
        GameSpeed = Mathf.Approximately(GameSpeed, 1f) ? 2f : 1f;
        Time.timeScale = GameSpeed;
    }

    public void StartNextWave()
    {
        if (!IsGameOver && waveSpawner != null)
        {
            waveSpawner.StartNextWave();
        }
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
