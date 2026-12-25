using UnityEngine;

public enum TileState
{
    Empty,
    Path,
    Blocked,
    Occupied
}

public class Tile : MonoBehaviour
{
    [SerializeField] private TileState state = TileState.Empty;

    public Vector2Int GridPosition { get; private set; }
    public TileState State => state;
    public Tower PlacedTower { get; private set; }
    public bool CanPlaceTower => state == TileState.Empty && PlacedTower == null;

    public void Initialize(Vector2Int gridPos, TileState initialState)
    {
        GridPosition = gridPos;
        state = initialState;
    }

    public void SetState(TileState newState)
    {
        state = newState;
    }

    public void SetTower(Tower tower)
    {
        PlacedTower = tower;
        state = tower != null ? TileState.Occupied : TileState.Empty;
    }
}