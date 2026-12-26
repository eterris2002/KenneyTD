using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    [SerializeField] private int width = 10;
    [SerializeField] private int height = 10;
    [SerializeField] private float tileSize = 1f;
    [SerializeField] private bool centerGrid = true;

    [Header("Prefabs & Rules")]
    [SerializeField] private Tile grassTilePrefab;
    [SerializeField] private PathRuleSet pathRuleSet;
    [SerializeField] private Transform tilesParent;

    [Header("Path & Waypoints")]
    [SerializeField] private Vector2Int[] pathCorners;
    [SerializeField] private WaypointPath waypointPath;
    [SerializeField] private float waypointYOffset = 0.25f;

    private Tile[,] _tiles;
    private readonly HashSet<Vector2Int> _pathCells = new();

    public int Width => width;
    public int Height => height;

    private void Awake()
    {
        ApplySelectedLevel();
        GenerateGrid();
    }

    private void ApplySelectedLevel()
    {
        if (LevelSession.SelectedLevel == null) return;

        LevelData level = LevelSession.SelectedLevel;
        width = level.gridWidth;
        height = level.gridHeight;

        if (level.pathCorners != null && level.pathCorners.Length >= 2)
        {
            pathCorners = level.pathCorners;
        }
    }

    public void GenerateGrid()
    {
        ClearExistingTiles();
        BuildPathCells();

        _tiles = new Tile[width, height];
        Transform parent = tilesParent != null ? tilesParent : transform;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2Int coord = new(x, y);
                Vector3 worldPos = GridToWorld(coord);

                if (_pathCells.Contains(coord))
                {
                    _tiles[x, y] = SpawnPathTile(coord, worldPos, parent);
                }
                else
                {
                    _tiles[x, y] = SpawnGrassTile(coord, worldPos, parent);
                }
            }
        }

        PopulateWaypoints();
    }

    private void ClearExistingTiles()
    {
        Transform parent = tilesParent != null ? tilesParent : transform;
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Transform child = parent.GetChild(i);
            if (waypointPath != null && child == waypointPath.transform) continue;
            Destroy(child.gameObject);
        }
    }

    private void BuildPathCells()
    {
        _pathCells.Clear();
        if (pathCorners == null || pathCorners.Length < 2) return;

        for (int i = 0; i < pathCorners.Length - 1; i++)
        {
            Vector2Int current = ClampToGrid(pathCorners[i]);
            Vector2Int target = ClampToGrid(pathCorners[i + 1]);
            _pathCells.Add(current);

            while (current != target)
            {
                if (current.x != target.x)
                    current.x += current.x < target.x ? 1 : -1;
                else if (current.y != target.y)
                    current.y += current.y < target.y ? 1 : -1;

                _pathCells.Add(current);
            }
        }
    }

    private Tile SpawnGrassTile(Vector2Int coord, Vector3 worldPos, Transform parent)
    {
        if (grassTilePrefab == null) return null;

        Tile tile = Instantiate(grassTilePrefab, worldPos, Quaternion.identity, parent);
        tile.name = $"Tile_{coord.x}_{coord.y}";
        tile.Initialize(coord, TileState.Empty);
        return tile;
    }

    private Tile SpawnPathTile(Vector2Int coord, Vector3 worldPos, Transform parent)
    {
        int bitmask = ComputePathBitmask(coord);

        Tile prefabToSpawn = grassTilePrefab;
        Quaternion rotation = Quaternion.identity;

        if (pathRuleSet != null && pathRuleSet.TryResolve(bitmask, out Tile matchedPrefab, out Quaternion matchedRot))
        {
            prefabToSpawn = matchedPrefab;
            rotation = matchedRot;
        }

        if (prefabToSpawn == null) return null;

        Tile tile = Instantiate(prefabToSpawn, worldPos, rotation, parent);
        tile.name = $"Path_{coord.x}_{coord.y}_M{bitmask}";
        tile.Initialize(coord, TileState.Path);
        return tile;
    }

    private int ComputePathBitmask(Vector2Int coord)
    {
        int mask = 0;
        if (_pathCells.Contains(coord + Vector2Int.up)) mask |= 1;    // North (+Z)
        if (_pathCells.Contains(coord + Vector2Int.right)) mask |= 2; // East  (+X)
        if (_pathCells.Contains(coord + Vector2Int.down)) mask |= 4;  // South (-Z)
        if (_pathCells.Contains(coord + Vector2Int.left)) mask |= 8;  // West  (-X)
        return mask;
    }

    private void PopulateWaypoints()
    {
        if (waypointPath == null || pathCorners == null || pathCorners.Length < 2) return;

        List<Vector3> worldWaypoints = new(pathCorners.Length);
        foreach (Vector2Int corner in pathCorners)
        {
            Vector3 pos = GridToWorld(ClampToGrid(corner));
            pos.y += waypointYOffset;
            worldWaypoints.Add(pos);
        }

        waypointPath.SetWaypoints(worldWaypoints);
    }

    public Vector3 GridToWorld(Vector2Int coord)
    {
        float xOffset = centerGrid ? (width - 1) * tileSize * 0.5f : 0f;
        float zOffset = centerGrid ? (height - 1) * tileSize * 0.5f : 0f;
        return new Vector3(coord.x * tileSize - xOffset, 0f, coord.y * tileSize - zOffset);
    }

    public void GetWorldBounds(out Vector2 min, out Vector2 max)
    {
        Vector3 bottomLeft = GridToWorld(Vector2Int.zero);
        Vector3 topRight = GridToWorld(new Vector2Int(Mathf.Max(0, width - 1), Mathf.Max(0, height - 1)));
        float halfTile = tileSize * 0.5f;

        min = new Vector2(bottomLeft.x - halfTile, bottomLeft.z - halfTile);
        max = new Vector2(topRight.x + halfTile, topRight.z + halfTile);
    }

    public Tile GetTile(Vector2Int coord)
    {
        if (_tiles == null || coord.x < 0 || coord.x >= width || coord.y < 0 || coord.y >= height)
            return null;
        return _tiles[coord.x, coord.y];
    }

    private Vector2Int ClampToGrid(Vector2Int coord)
    {
        return new Vector2Int(
            Mathf.Clamp(coord.x, 0, width - 1),
            Mathf.Clamp(coord.y, 0, height - 1)
        );
    }
}