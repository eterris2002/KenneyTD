using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class BuildMenuUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlacementController placementController;
    [SerializeField] private TowerData[] buildableTowers;
    [SerializeField] private Transform buttonContainer;
    [SerializeField] private Button buttonPrefab;

    [Header("Highlight Colors")]
    [SerializeField] private Color selectedColor = new(0.25f, 0.75f, 0.45f);
    [SerializeField] private Color defaultColor = new(0.9f, 0.9f, 0.9f);

    private readonly List<Button> _buttons = new();
    private int _selectedIndex = -1;

    private void Start()
    {
        BuildButtons();

        if (EconomyManager.Instance != null)
            EconomyManager.Instance.OnGoldChanged += _ => RefreshAffordability();

        if (buildableTowers != null && buildableTowers.Length > 0)
            SelectIndex(0);

        RefreshAffordability();
    }

    private void Update()
    {
        int hotkey = GetNumberHotkeyPressed();
        if (hotkey >= 0 && hotkey < _buttons.Count)
        {
            SelectIndex(hotkey);
        }
    }

    private void BuildButtons()
    {
        if (buildableTowers == null || buttonContainer == null || buttonPrefab == null) return;

        for (int i = 0; i < buildableTowers.Length; i++)
        {
            TowerData data = buildableTowers[i];
            if (data == null) continue;

            int index = i;
            Button btn = Instantiate(buttonPrefab, buttonContainer);
            btn.name = $"BuildBtn_{data.towerName}";

            TextMeshProUGUI label = btn.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
            {
                label.text = $"[{i + 1}] {data.towerName}\n{data.buildCost}g";
            }

            btn.onClick.AddListener(() => SelectIndex(index));
            _buttons.Add(btn);
        }
    }

    public void SelectIndex(int index)
    {
        if (index < 0 || index >= buildableTowers.Length) return;

        _selectedIndex = index;
        placementController?.SelectBuildTower(buildableTowers[index]);
        RefreshVisuals();
    }

    private void RefreshAffordability()
    {
        if (EconomyManager.Instance == null) return;

        for (int i = 0; i < _buttons.Count; i++)
        {
            bool canAfford = EconomyManager.Instance.CanAfford(buildableTowers[i].buildCost);
            _buttons[i].interactable = canAfford;
        }
    }

    private void RefreshVisuals()
    {
        for (int i = 0; i < _buttons.Count; i++)
        {
            Image img = _buttons[i].GetComponent<Image>();
            if (img != null)
            {
                img.color = (i == _selectedIndex) ? selectedColor : defaultColor;
            }
        }
    }

    private static int GetNumberHotkeyPressed()
    {
#if ENABLE_INPUT_SYSTEM
        Keyboard kb = Keyboard.current;
        if (kb == null) return -1;
        if (kb.digit1Key.wasPressedThisFrame) return 0;
        if (kb.digit2Key.wasPressedThisFrame) return 1;
        if (kb.digit3Key.wasPressedThisFrame) return 2;
        if (kb.digit4Key.wasPressedThisFrame) return 3;
        return -1;
#else
        if (Input.GetKeyDown(KeyCode.Alpha1)) return 0;
        if (Input.GetKeyDown(KeyCode.Alpha2)) return 1;
        if (Input.GetKeyDown(KeyCode.Alpha3)) return 2;
        if (Input.GetKeyDown(KeyCode.Alpha4)) return 3;
        return -1;
#endif
    }
}