using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TowerInspectUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlacementController placementController;
    [SerializeField] private GameObject panelRoot;

    [Header("Info Text")]
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI statsText;

    [Header("Buttons")]
    [SerializeField] private Button upgradeButton;
    [SerializeField] private TextMeshProUGUI upgradeButtonText;
    [SerializeField] private Button sellButton;
    [SerializeField] private TextMeshProUGUI sellButtonText;
    [SerializeField] private Button targetingButton;
    [SerializeField] private TextMeshProUGUI targetingButtonText;

    private Tower _currentTower;

    private void Start()
    {
        if (panelRoot != null) panelRoot.SetActive(false);

        if (placementController != null)
        {
            placementController.OnTowerSelected += Show;
            placementController.OnTowerDeselected += Hide;
        }

        if (EconomyManager.Instance != null)
            EconomyManager.Instance.OnGoldChanged += _ => Refresh();

        if (upgradeButton != null)
            upgradeButton.onClick.AddListener(() => placementController?.UpgradeSelectedTower());

        if (sellButton != null)
            sellButton.onClick.AddListener(() => placementController?.SellSelectedTower());

        if (targetingButton != null)
            targetingButton.onClick.AddListener(HandleCycleTargeting);
    }

    private void OnDestroy()
    {
        if (placementController != null)
        {
            placementController.OnTowerSelected -= Show;
            placementController.OnTowerDeselected -= Hide;
        }
    }

    private void Show(Tower tower)
    {
        _currentTower = tower;
        if (panelRoot != null) panelRoot.SetActive(true);
        Refresh();
    }

    private void Hide()
    {
        _currentTower = null;
        if (panelRoot != null) panelRoot.SetActive(false);
    }

    private void HandleCycleTargeting()
    {
        if (_currentTower == null) return;
        _currentTower.CycleTargetingMode();
        Refresh();
    }

    private void Refresh()
    {
        if (_currentTower == null || _currentTower.Data == null) return;

        TowerData d = _currentTower.Data;
        if (titleText != null) titleText.text = d.towerName;
        if (statsText != null) statsText.text = $"DMG: {d.damage}  |  RNG: {d.range}  |  SPD: {d.fireRate}/s";

        if (targetingButtonText != null)
            targetingButtonText.text = $"Target: {_currentTower.CurrentTargeting}";

        if (sellButtonText != null)
            sellButtonText.text = $"Sell (+{_currentTower.GetSellValue()}g)";

        if (upgradeButton != null && upgradeButtonText != null)
        {
            if (d.nextUpgrade != null)
            {
                bool canAfford = EconomyManager.Instance != null && EconomyManager.Instance.CanAfford(d.nextUpgrade.buildCost);
                upgradeButton.interactable = canAfford;
                upgradeButtonText.text = $"Upgrade ({d.nextUpgrade.buildCost}g)";
            }
            else
            {
                upgradeButton.interactable = false;
                upgradeButtonText.text = "MAX LEVEL";
            }
        }
    }
}