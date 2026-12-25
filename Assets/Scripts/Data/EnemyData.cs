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
}