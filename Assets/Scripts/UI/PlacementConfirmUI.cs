using UnityEngine;
using UnityEngine.UI;

public class PlacementConfirmUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlacementController placementController;
    [SerializeField] private RectTransform panelRoot;
    [SerializeField] private Button confirmButton;
    [SerializeField] private Button cancelButton;

    [Header("Positioning")]
    [Tooltip("World-space height above the tile where the buttons float.")]
    [SerializeField] private Vector3 worldOffset = new(0f, 1.35f, 0f);

    private Camera _mainCamera;
    private Transform _targetTile;
    private TowerData _pendingData;

    private void Awake()
    {
        _mainCamera = Camera.main;
        if (panelRoot != null) panelRoot.gameObject.SetActive(false);
    }

    private void Start()
    {
        if (placementController != null)
        {
            placementController.OnPlacementPending += HandlePending;
            placementController.OnPlacementCleared += HandleCleared;
        }

        if (EconomyManager.Instance != null)
            EconomyManager.Instance.OnGoldChanged += _ => RefreshConfirmInteractable();

        if (confirmButton != null)
            confirmButton.onClick.AddListener(() => placementController?.ConfirmPendingPlacement());

        if (cancelButton != null)
            cancelButton.onClick.AddListener(() => placementController?.CancelPendingPlacement());
    }

    private void OnDestroy()
    {
        if (placementController != null)
        {
            placementController.OnPlacementPending -= HandlePending;
            placementController.OnPlacementCleared -= HandleCleared;
        }
    }

    private void HandlePending(Tile tile, TowerData data)
    {
        _targetTile = tile.transform;
        _pendingData = data;

        if (panelRoot != null)
        {
            panelRoot.gameObject.SetActive(true);
            UpdateScreenPosition();
        }

        RefreshConfirmInteractable();
    }

    private void HandleCleared()
    {
        _targetTile = null;
        _pendingData = null;

        if (panelRoot != null)
            panelRoot.gameObject.SetActive(false);
    }

    private void RefreshConfirmInteractable()
    {
        if (confirmButton == null || _pendingData == null) return;
        bool canAfford = EconomyManager.Instance != null && EconomyManager.Instance.CanAfford(_pendingData.buildCost);
        confirmButton.interactable = canAfford;
    }

    private void LateUpdate()
    {
        if (_targetTile != null && panelRoot != null && panelRoot.gameObject.activeSelf)
        {
            UpdateScreenPosition();
        }
    }

    private void UpdateScreenPosition()
    {
        if (_mainCamera == null) return;
        Vector3 screenPos = _mainCamera.WorldToScreenPoint(_targetTile.position + worldOffset);
        panelRoot.position = screenPos;
    }
}