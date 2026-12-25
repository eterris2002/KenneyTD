using UnityEngine;

public enum TargetingMode
{
    First,      // Furthest along the path
    Closest,
    Strongest,  // Highest current HP
    Weakest     // Lowest current HP
}

[CreateAssetMenu(fileName = "NewTowerData", menuName = "TD/Tower Data")]
public class TowerData : ScriptableObject
{
    [Header("Identity")]
    public string towerName = "Cannon";
    public Tower prefab;

    [Header("Combat")]
    [Min(1)] public int buildCost = 50;
    [Min(0.5f)] public float range = 4f;
    [Min(0.1f)] public float fireRate = 1f;
    [Min(1f)] public float damage = 10f;
    public TargetingMode defaultTargeting = TargetingMode.First;

    [Header("Projectile")]
    public Projectile projectilePrefab;
    [Min(1f)] public float projectileSpeed = 12f;

    [Header("Upgrade")]
    public TowerData nextUpgrade;

    [Header("Effects (Optional)")]
    [Tooltip("0 = single target. Greater than 0 = AoE damage radius.")]
    [Min(0f)] public float splashRadius = 0f;
    [Tooltip("Fraction of enemy speed removed (e.g., 0.4 = 40% slower).")]
    [Range(0f, 0.9f)] public float slowPercent = 0f;
    [Min(0f)] public float slowDuration = 0f;

    [Header("Audio & VFX")]
    public AudioClip fireSound;
    public AudioClip impactSound;
    public GameObject impactVfxPrefab;
}