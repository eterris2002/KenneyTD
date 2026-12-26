using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemyData", menuName = "TD/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("Identity")]
    public string enemyName = "Basic Enemy";
    public Enemy prefab;

    [Header("Stats")]
    [Min(1f)] public float maxHealth = 20f;
    [Min(0.1f)] public float moveSpeed = 2.5f;

    [Header("Economy & Lives")]
    [Min(0)] public int goldReward = 10;
    [Min(1)] public int lifePenalty = 1;

    [Header("Resistances")]
    [Tooltip("Flat damage subtracted from every hit (minimum 1 damage is always dealt).")]
    [Min(0f)] public float armor = 0f;

    [Tooltip("0 = full slow, 0.5 = half slow effect, 1 = immune to slow.")]
    [Range(0f, 1f)] public float slowResistance = 0f;
}