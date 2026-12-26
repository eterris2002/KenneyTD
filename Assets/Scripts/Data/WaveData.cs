using System;
using UnityEngine;

[Serializable]
public struct WaveGroup
{
    public EnemyData enemyData;
    [Min(1)] public int count;
    [Min(0.1f)] public float spawnInterval;
    [Min(0f)] public float delayBeforeGroup;
}

[CreateAssetMenu(fileName = "Wave_New", menuName = "TD/Wave Data")]
public class WaveData : ScriptableObject
{
    public string waveName = "Wave 1";
    public WaveGroup[] groups;
    [Min(0)] public int waveClearBonus = 25;
}