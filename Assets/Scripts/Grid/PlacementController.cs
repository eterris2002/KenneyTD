using System;
using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PlacementController : MonoBehaviour
{
    [Header("Placement Settings")]
    [SerializeField] private TowerData buildTower;
    [SerializeField] private LayerMask tileLayer;
    [SerializeField] private float placementYOffset = 0.2f;

    [Header("Visual Preview")]
    [SerializeField] private RangeIndicator rangeIndicator;
    [SerializeField] private TowerGhost towerGhost;
    [SerializeField] private Color validColor = new(0.2f, 0.9f, 0.4f, 0.45f);
    [SerializeField] private Color invalidColor = new(0.95f, 0.25f, 0.25f, 0.45f);
    [SerializeField] private Color inspectColor = new(0.2f, 0.8f, 1f, 0.85f);

    public Tower SelectedTower { get; private set; }
    public Tile SelectedTile { get; private set; }
    public bool HasPendingPlacement => _pendingTile != null;

    public event Action<Tower> OnTowerSelected;
    public event Action OnTowerDeselected;
    public event Action<Tile, TowerData> OnPlacementPending;
    public event Action OnPlacementCleared;

    private Camera _mainCamera;
    private Tile _pendingTile;

    private void Awake()
    {
        _mainCamera = Camera.main;
    }

    private void Start()
    {
        if (towerGhost != null && buildTower != null)
            towerGhost.SetTower(buildTower);
    }

    public void SelectBuildTower(TowerData towerData)
    {
        buildTower = towerData;
        DeselectPlacedTower();

        if (towerGhost != null)
            towerGhost.SetTower(buildTower);

        // If a tile is already locked for confirmation, update the preview to the new tower
        if (_pendingTile != null)
        {
            if (buildTower != null && _pendingTile.CanPlaceTower)
                OnPlacementPending?.Invoke(_pendingTile, buildTower);
            else
                CancelPendingPlacement();
        }
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        if (WasCancelPressed())
        {
            if (HasPendingPlacement)
                CancelPendingPlacement();
            else
                DeselectPlacedTower();
            return;
        }

        if (HasPendingPlacement && WasConfirmKeyPressed())
        {
            ConfirmPendingPlacement();
            return;
        }

        // Prevent clicking through HUD buttons onto tiles underneath
        bool pointerOverUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        if (pointerOverUI)
        {
            // Keep locked ghost/inspect range visible while hovering UI buttons
            if (!HasPendingPlacement && SelectedTower == null)
                HideHoverPreviews();
            return;
        }

        Tile hoveredTile = RaycastTile();
        UpdatePreviews(hoveredTile);

        if (!WasLeftClickPressed()) return;

        if (hoveredTile == null)
        {
            CancelPendingPlacement();
            DeselectPlacedTower();
            return;
        }

        if (hoveredTile.PlacedTower != null)
        {
            CancelPendingPlacement();
            SelectPlacedTower(hoveredTile);
        }
        else if (hoveredTile.CanPlaceTower && buildTower != null)
        {
            // Lock ghost onto this tile and show Confirm/Cancel buttons
            DeselectPlacedTower();
            _pendingTile = hoveredTile;
            OnPlacementPending?.Invoke(_pendingTile, buildTower);
        }
        else
        {
            CancelPendingPlacement();
            DeselectPlacedTower();
        }
    }

    private Tile RaycastTile()
    {
        Ray ray = _mainCamera.ScreenPointToRay(GetPointerPosition());
        if (Physics.Raycast(ray, out RaycastHit hit, 100f, tileLayer))
        {
            return hit.collider.GetComponentInParent<Tile>();
        }
        return null;
    }

    private void UpdatePreviews(Tile hoveredTile)
    {
        // 1. Inspecting an already-placed tower
        if (SelectedTower != null)
        {
            if (towerGhost != null) towerGhost.Hide();
            if (rangeIndicator != null)
                rangeIndicator.Show(SelectedTile.transform.position, SelectedTower.Data.range, inspectColor);
            return;
        }

        // 2. Locked pending placement (awaiting tick/cross confirmation)
        if (_pendingTile != null && buildTower != null)
        {
            ShowPlacementPreview(_pendingTile);
            return;
        }

        // 3. Free hover preview
        if (hoveredTile != null && buildTower != null)
        {
            ShowPlacementPreview(hoveredTile);
        }
        else
        {
            HideHoverPreviews();
        }
    }

    private void ShowPlacementPreview(Tile tile)
    {
        bool canAfford = EconomyManager.Instance != null && EconomyManager.Instance.CanAfford(buildTower.buildCost);
        bool valid = tile.CanPlaceTower && canAfford;
        Color color = valid ? validColor : invalidColor;

        if (rangeIndicator != null)
        {
            Color ringColor = new(color.r, color.g, color.b, 0.85f);
            rangeIndicator.Show(tile.transform.position, buildTower.range, ringColor);
        }

        if (towerGhost != null)
        {
            Vector3 ghostPos = tile.transform.position + Vector3.up * placementYOffset;
            towerGhost.Show(ghostPos, color);
        }
    }

    private void HideHoverPreviews()
    {
        if (rangeIndicator != null) rangeIndicator.Hide();
        if (towerGhost != null) towerGhost.Hide();
    }

    public void ConfirmPendingPlacement()
    {
        if (_pendingTile == null || buildTower == null || !_pendingTile.CanPlaceTower)
        {
            CancelPendingPlacement();
            return;
        }

        if (EconomyManager.Instance == null || !EconomyManager.Instance.TrySpend(buildTower.buildCost))
            return;

        Vector3 spawnPos = _pendingTile.transform.position + Vector3.up * placementYOffset;
        Tower tower = Instantiate(buildTower.prefab, spawnPos, Quaternion.identity);
        tower.Initialize(buildTower);
        _pendingTile.SetTower(tower);
        AudioManager.Instance?.PlayBuild();

        CancelPendingPlacement();
    }

    public void CancelPendingPlacement()
    {
        if (_pendingTile == null) return;
        _pendingTile = null;
        HideHoverPreviews();
        OnPlacementCleared?.Invoke();
    }

    private void SelectPlacedTower(Tile tile)
    {
        SelectedTile = tile;
        SelectedTower = tile.PlacedTower;
        OnTowerSelected?.Invoke(SelectedTower);
    }

    public void DeselectPlacedTower()
    {
        if (SelectedTower == null) return;
        SelectedTower = null;
        SelectedTile = null;
        if (rangeIndicator != null) rangeIndicator.Hide();
        OnTowerDeselected?.Invoke();
    }

    public void UpgradeSelectedTower()
    {
        if (SelectedTower == null || SelectedTile == null) return;

        TowerData next = SelectedTower.Data.nextUpgrade;
        if (next == null || next.prefab == null) return;
        if (!EconomyManager.Instance.TrySpend(next.buildCost)) return;

        int priorGold = SelectedTower.TotalInvestedGold;
        TargetingMode prevTargeting = SelectedTower.CurrentTargeting;
        Vector3 pos = SelectedTower.transform.position;

        Destroy(SelectedTower.gameObject);

        Tower upgraded = Instantiate(next.prefab, pos, Quaternion.identity);
        upgraded.Initialize(next, priorGold, prevTargeting);
        SelectedTile.SetTower(upgraded);
        SelectedTower = upgraded;

        AudioManager.Instance?.PlayUpgrade();

        OnTowerSelected?.Invoke(SelectedTower);
    }

    public void SellSelectedTower()
    {
        if (SelectedTower == null || SelectedTile == null) return;

        EconomyManager.Instance.AddGold(SelectedTower.GetSellValue());
        Destroy(SelectedTower.gameObject);
        SelectedTile.SetTower(null);
        DeselectPlacedTower();
        AudioManager.Instance?.PlaySell();
    }

    private static bool WasLeftClickPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
#else
        return Input.GetMouseButtonDown(0);
#endif
    }

    private static bool WasCancelPressed()
    {
#if ENABLE_INPUT_SYSTEM
        bool esc = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        bool rightClick = Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame;
        return esc || rightClick;
#else
        return Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1);
#endif
    }

    private static bool WasConfirmKeyPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null &&
               (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);
#endif
    }

    private static Vector2 GetPointerPosition()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
#else
        return Input.mousePosition;
#endif
    }
}