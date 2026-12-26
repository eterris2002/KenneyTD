using System;
using UnityEngine;

public class EconomyManager : MonoBehaviour
{
    public static EconomyManager Instance { get; private set; }

    [SerializeField] private int startingGold = 150;
    [SerializeField] private WaveSpawner waveSpawner;

    public int CurrentGold { get; private set; }
    public event Action<int> OnGoldChanged;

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
            startingGold = LevelSession.SelectedLevel.startingGold;
        }
        CurrentGold = startingGold;
    }

    private void OnEnable()
    {
        if (waveSpawner != null)
        {
            waveSpawner.OnEnemySpawned += HandleEnemySpawned;
        }
    }

    private void OnDisable()
    {
        if (waveSpawner != null)
        {
            waveSpawner.OnEnemySpawned -= HandleEnemySpawned;
        }
    }

    private void HandleEnemySpawned(Enemy enemy)
    {
        enemy.OnDeath += HandleEnemyDeath;
    }

    private void HandleEnemyDeath(Enemy enemy)
    {
        enemy.OnDeath -= HandleEnemyDeath;
        AddGold(enemy.Data.goldReward);
    }

    public bool CanAfford(int cost) => CurrentGold >= cost;

    public bool TrySpend(int cost)
    {
        if (!CanAfford(cost)) return false;

        CurrentGold -= cost;
        OnGoldChanged?.Invoke(CurrentGold);
        Debug.Log($"Spent {cost} gold. Remaining: {CurrentGold}");
        return true;
    }

    public void AddGold(int amount)
    {
        if (amount <= 0) return;

        CurrentGold += amount;
        OnGoldChanged?.Invoke(CurrentGold);
        Debug.Log($"+{amount} gold! Total: {CurrentGold}");
    }
}