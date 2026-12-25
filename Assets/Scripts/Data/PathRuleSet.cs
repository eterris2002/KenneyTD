using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NewPathRuleSet", menuName = "TD/Path Rule Set")]
public class PathRuleSet : ScriptableObject
{
    [Serializable]
    public struct TileRule
    {
        public Tile prefab;
        [Tooltip("Base Y rotation to align this FBX to the canonical orientation.")]
        public float baseYawOffset;
    }

    [Header("Canonical Orientations at 0°")]
    [Tooltip("0° = connects North (+Z) and South (-Z).")]
    public TileRule straight;

    [Tooltip("0° = connects North (+Z) and East (+X).")]
    public TileRule corner;

    [Tooltip("0° = connects North (+Z) only. Optional (falls back to Straight).")]
    public TileRule endCap;

    [Tooltip("0° = connects North, East, and South (wall on West). Optional.")]
    public TileRule tJunction;

    [Tooltip("Connects all 4 sides. Optional.")]
    public TileRule crossroads;

    public bool TryResolve(int mask, out Tile prefab, out Quaternion rotation)
    {
        TileRule rule;
        float yaw;

        switch (mask)
        {
            // Straight (N+S or E+W)
            case 5:  rule = straight; yaw = 0f;  break;
            case 10: rule = straight; yaw = 90f; break;

            // Corners (N+E, E+S, S+W, W+N)
            case 3:  rule = corner; yaw = 0f;   break;
            case 6:  rule = corner; yaw = 90f;  break;
            case 12: rule = corner; yaw = 180f; break;
            case 9:  rule = corner; yaw = 270f; break;

            // End caps (falls back to straight if no endCap prefab is assigned)
            case 1:  rule = HasPrefab(endCap) ? endCap : straight; yaw = 0f;   break;
            case 2:  rule = HasPrefab(endCap) ? endCap : straight; yaw = 90f;  break;
            case 4:  rule = HasPrefab(endCap) ? endCap : straight; yaw = HasPrefab(endCap) ? 180f : 0f;  break;
            case 8:  rule = HasPrefab(endCap) ? endCap : straight; yaw = HasPrefab(endCap) ? 270f : 90f; break;

            // T-Junctions (missing W, N, E, S)
            case 7:  rule = tJunction; yaw = 0f;   break;
            case 14: rule = tJunction; yaw = 90f;  break;
            case 13: rule = tJunction; yaw = 180f; break;
            case 11: rule = tJunction; yaw = 270f; break;

            // Crossroads (all 4)
            case 15: rule = crossroads; yaw = 0f; break;

            // Isolated tile (0)
            default:
                rule = straight;
                yaw = 0f;
                break;
        }

        prefab = rule.prefab != null ? rule.prefab : straight.prefab;
        rotation = Quaternion.Euler(0f, yaw + rule.baseYawOffset, 0f);
        return prefab != null;
    }

    private static bool HasPrefab(TileRule rule) => rule.prefab != null;
}