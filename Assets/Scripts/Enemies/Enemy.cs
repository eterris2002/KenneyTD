using System;
using UnityEngine;

[RequireComponent(typeof(EnemyMover))]
public class Enemy : MonoBehaviour
{
    public EnemyData Data { get; private set; }
    public float CurrentHealth { get; private set; }
    public EnemyMover Mover { get; private set; }

    public event Action<Enemy> OnDeath;
    public event Action<Enemy> OnReachedEnd;
    public event Action<float, float> OnHealthChanged; // (currentHealth, maxHealth)

    private void Awake()
    {
        Mover = GetComponent<EnemyMover>();
    }

    private void OnEnable()
    {
        Mover.OnPathCompleted += HandlePathCompleted;
    }

    private void OnDisable()
    {
        Mover.OnPathCompleted -= HandlePathCompleted;
    }

    public void Initialize(EnemyData data, WaypointPath path)
    {
        Data = data;
        CurrentHealth = data.maxHealth;
        OnHealthChanged?.Invoke(CurrentHealth, Data.maxHealth);
        Mover.Initialize(path, data.moveSpeed);
    }

    public void ApplySlow(float slowPercent, float duration)
    {
        float effectiveSlow = slowPercent * (1f - Data.slowResistance);
        if (effectiveSlow > 0f)
        {
            Mover.ApplySlow(effectiveSlow, duration);
        }
    }

    public void TakeDamage(float amount)
    {
        if (CurrentHealth <= 0f) return;

        float mitigatedDamage = Mathf.Max(1f, amount - Data.armor);
        CurrentHealth = Mathf.Max(0f, CurrentHealth - mitigatedDamage);
        OnHealthChanged?.Invoke(CurrentHealth, Data.maxHealth);

        if (CurrentHealth <= 0f)
        {
            AudioManager.Instance?.PlayEnemyDeath();
            OnDeath?.Invoke(this);
            Destroy(gameObject);
        }
    }

    private void HandlePathCompleted()
    {
        OnReachedEnd?.Invoke(this);
        Destroy(gameObject);
    }
}