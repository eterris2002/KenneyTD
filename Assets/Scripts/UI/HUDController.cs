using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    [Header("HUD Text")]
    [SerializeField] private TextMeshProUGUI goldText;
    [SerializeField] private TextMeshProUGUI livesText;
    [SerializeField] private TextMeshProUGUI waveText;

    [Header("Controls")]
    [SerializeField] private Button nextWaveButton;
    [SerializeField] private Button speedButton;
    [SerializeField] private TextMeshProUGUI speedButtonText;

    [Header("End Screen")]
    [SerializeField] private GameObject endPanel;
    [SerializeField] private TextMeshProUGUI endTitleText;
    [SerializeField] private Button restartButton;

    [SerializeField] private Button mainMenuButton;

    private void Start()
    {
        if (endPanel != null) endPanel.SetActive(false);

        if (EconomyManager.Instance != null)
        {
            EconomyManager.Instance.OnGoldChanged += UpdateGold;
            UpdateGold(EconomyManager.Instance.CurrentGold);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnLivesChanged += UpdateLives;
            GameManager.Instance.OnWaveChanged += UpdateWave;
            GameManager.Instance.OnGameOver += ShowEndScreen;

            UpdateLives(GameManager.Instance.CurrentLives);
            UpdateWave(GameManager.Instance.CurrentWave, GameManager.Instance.TotalWaves);
        }

        if (nextWaveButton != null)
            nextWaveButton.onClick.AddListener(() => GameManager.Instance?.StartNextWave());

        if (speedButton != null)
            speedButton.onClick.AddListener(HandleSpeedToggle);

        if (restartButton != null)
            restartButton.onClick.AddListener(() => GameManager.Instance?.RestartLevel());

        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(() => GameManager.Instance?.ReturnToMainMenu());    

        RefreshSpeedLabel();
    }

    private void OnDestroy()
    {
        if (EconomyManager.Instance != null)
            EconomyManager.Instance.OnGoldChanged -= UpdateGold;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnLivesChanged -= UpdateLives;
            GameManager.Instance.OnWaveChanged -= UpdateWave;
            GameManager.Instance.OnGameOver -= ShowEndScreen;
        }
    }

    private void UpdateGold(int amount)
    {
        if (goldText != null) goldText.text = $"Gold: {amount}";
    }

    private void UpdateLives(int lives)
    {
        if (livesText != null) livesText.text = $"Lives: {lives}";
    }

    private void UpdateWave(int current, int total)
    {
        if (waveText != null) waveText.text = $"Wave: {current} / {total}";
    }

    private void HandleSpeedToggle()
    {
        GameManager.Instance?.ToggleGameSpeed();
        RefreshSpeedLabel();
    }

    private void RefreshSpeedLabel()
    {
        if (speedButtonText != null && GameManager.Instance != null)
            speedButtonText.text = $"{GameManager.Instance.GameSpeed:0}x";
    }

    private void ShowEndScreen(bool victory)
    {
        if (endPanel != null) endPanel.SetActive(true);
        if (endTitleText != null) endTitleText.text = victory ? "VICTORY!" : "DEFEAT";
    }
}