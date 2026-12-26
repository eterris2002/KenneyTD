using UnityEngine;

[CreateAssetMenu(fileName = "Level_01", menuName = "TD/Level Data")]
public class LevelData : ScriptableObject
{
    [Header("Display Info")]
    public string levelId = "level_01";
    public string levelName = "1. Meadow Crossing";

    [Header("Starting Resources")]
    [Min(0)] public int startingGold = 150;
    [Min(1)] public int startingLives = 20;

    [Header("Map Layout")]
    [Min(4)] public int gridWidth = 10;
    [Min(4)] public int gridHeight = 10;
    [Tooltip("Grid coordinates (x, y) defining the path corners from spawn to exit.")]
    public Vector2Int[] pathCorners;

    [Header("Waves")]
    public WaveData[] waves;
}