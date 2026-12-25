using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewWaveData", menuName = "TD/Wave Data")]
public class WaveData : ScriptableObject
{
    [Serializable]
    public struct SpawnGroup
    {
        public EnemyData enemy;
        [Min(1)] public int count;
        [Min(0.05f)] public float spawnInterval;
        [Min(0f)] public float delayAfterGroup;
    }

    public List<SpawnGroup> groups = new();
}