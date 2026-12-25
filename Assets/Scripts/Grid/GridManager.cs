using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    [Tooltip("Match this to your Kenney ground tile width (typically 1.0 or 2.0).")]
    [SerializeField] private float cellSize = 1f;
    [SerializeField] private Vector2Int gridSize = new(12, 8);

    [Header("Tiles & Auto-Tiling")]
    [SerializeField] private Tile defaultTilePrefab;
    [SerializeField] private PathRuleSet pathRuleSet;
    [SerializeField] private WaypointPath[] waypointPaths;
    [SerializeField] private bool generateOnStart = true;

    private readonly Dictionary<Vector2Int, Tile> _tiles = new();

    public float CellSize => cellSize;

    private void Awake()
    {
        RegisterExistingTiles();
    }

    private void Start()
    {
        if (generateOnStart && _tiles.Count == 0 && defaultTilePrefab != null)
        {
            GenerateGrid();
        }
        else if (waypointPaths != null && waypointPaths.Length > 0)
        {
            MarkExistingPathTiles();
        }
    }

    public void RegisterExistingTiles()
    {
        _tiles.Clear();
        Tile[] childTiles = GetComponentsInChildren<Tile>();

        foreach (Tile tile in childTiles)
        {
            Vector2Int coords = WorldToGrid(tile.transform.position);
            tile.transform.position = GridToWorld(coords);
            tile.Initialize(coords, tile.State);
            _tiles[coords] = tile;
        }
    }

    private void GenerateGrid()
    {
        HashSet<Vector2Int> pathSet = CollectAllPathCells();

        // 1. Grass tiles everywhere NOT on a path
        for (int x = 0; x < gridSize.x; x++)
        {
            for (int z = 0; z < gridSize.y; z++)
            {
                Vector2Int coords = new(x, z);
                if (pathSet.Contains(coords)) continue;

                Tile tile = Instantiate(defaultTilePrefab, GridToWorld(coords), Quaternion.identity, transform);
                tile.name = $"Tile_{x}_{z}";
                tile.Initialize(coords, TileState.Empty);
                _tiles[coords] = tile;
            }
        }

        // 2. Auto-tiled road pieces using 4-bit neighbor bitmasking
        foreach (Vector2Int coords in pathSet)
        {
            int mask = ComputeNeighborMask(coords, pathSet);
            Tile prefab = defaultTilePrefab;
            Quaternion rotation = Quaternion.identity;

            if (pathRuleSet != null && pathRuleSet.TryResolve(mask, out Tile resolved, out Quaternion resolvedRot))
            {
                prefab = resolved;
                rotation = resolvedRot;
            }

            Tile pathTile = Instantiate(prefab, GridToWorld(coords), rotation, transform);
            pathTile.name = $"Path_{coords.x}_{coords.y}_M{mask}";
            pathTile.Initialize(coords, TileState.Path);
            _tiles[coords] = pathTile;
        }
    }

    private void MarkExistingPathTiles()
    {
        foreach (Vector2Int coords in CollectAllPathCells())
        {
            if (_tiles.TryGetValue(coords, out Tile tile))
            {
                tile.SetState(TileState.Path);
            }
        }
    }

    private HashSet<Vector2Int> CollectAllPathCells()
    {
        HashSet<Vector2Int> cells = new();
        if (waypointPaths == null) return cells;

        foreach (WaypointPath path in waypointPaths)
        {
            if (path == null || path.Count < 2) continue;

            for (int i = 0; i < path.Count - 1; i++)
            {
                Vector2Int current = WorldToGrid(path.GetWaypointPosition(i));
                Vector2Int end = WorldToGrid(path.GetWaypointPosition(i + 1));
                cells.Add(current);

                while (current != end)
                {
                    if (current.x != end.x)
                        current.x += current.x < end.x ? 1 : -1;
                    else if (current.y != end.y)
                        current.y += current.y < end.y ? 1 : -1;

                    cells.Add(current);
                }
            }
        }

        return cells;
    }

    private static int ComputeNeighborMask(Vector2Int coords, HashSet<Vector2Int> pathSet)
    {
        int mask = 0;
        if (pathSet.Contains(coords + Vector2Int.up))    mask |= 1; // North (+Z)
        if (pathSet.Contains(coords + Vector2Int.right)) mask |= 2; // East  (+X)
        if (pathSet.Contains(coords + Vector2Int.down))  mask |= 4; // South (-Z)
        if (pathSet.Contains(coords + Vector2Int.left))  mask |= 8; // West  (-X)
        return mask;
    }

    public Vector2Int WorldToGrid(Vector3 worldPos)
    {
        Vector3 localPos = worldPos - transform.position;
        int x = Mathf.RoundToInt(localPos.x / cellSize);
        int z = Mathf.RoundToInt(localPos.z / cellSize);
        return new Vector2Int(x, z);
    }

    public Vector3 GridToWorld(Vector2Int coords, float yOffset = 0f)
    {
        return transform.position + new Vector3(coords.x * cellSize, yOffset, coords.y * cellSize);
    }

    public bool TryGetTile(Vector2Int coords, out Tile tile)
    {
        return _tiles.TryGetValue(coords, out tile);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 1f, 1f, 0.25f);
        for (int x = 0; x < gridSize.x; x++)
        {
            for (int z = 0; z < gridSize.y; z++)
            {
                Vector3 center = GridToWorld(new Vector2Int(x, z));
                Gizmos.DrawWireCube(center, new Vector3(cellSize, 0.05f, cellSize));
            }
        }
    }
}