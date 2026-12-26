using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject titlePanel;
    [SerializeField] private GameObject levelSelectPanel;

    [Header("Title Buttons")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button quitButton;

    [Header("Level Select")]
    [SerializeField] private Button backButton;
    [SerializeField] private LevelData[] levels;
    [SerializeField] private Transform levelButtonContainer;
    [SerializeField] private Button levelButtonPrefab;
    [SerializeField] private string gameSceneName = "GameScene";

    private void Start()
    {
        Time.timeScale = 1f;

        if (playButton != null)
            playButton.onClick.AddListener(ShowLevelSelect);

        if (backButton != null)
            backButton.onClick.AddListener(ShowTitle);

        if (quitButton != null)
            quitButton.onClick.AddListener(QuitGame);

        BuildLevelButtons();
        ShowTitle();
    }

    private void BuildLevelButtons()
    {
        if (levels == null || levelButtonContainer == null || levelButtonPrefab == null) return;

        foreach (LevelData level in levels)
        {
            if (level == null) continue;

            LevelData capturedLevel = level;
            Button btn = Instantiate(levelButtonPrefab, levelButtonContainer);
            btn.name = $"LevelBtn_{level.levelId}";

            TextMeshProUGUI label = btn.GetComponentInChildren<TextMeshProUGUI>();
            if (label != null)
            {
                int waveCount = level.waves != null ? level.waves.Length : 0;
                string badge = LevelSession.IsCompleted(level) ? "  [CLEARED]" : "";
                label.text = $"{level.levelName}{badge}\n{waveCount} Waves  |  {level.startingGold}g";
            }

            btn.onClick.AddListener(() => LoadLevel(capturedLevel));
        }
    }

    private void LoadLevel(LevelData level)
    {
        LevelSession.SelectedLevel = level;
        SceneManager.LoadScene(gameSceneName);
    }

    private void ShowTitle()
    {
        if (titlePanel != null) titlePanel.SetActive(true);
        if (levelSelectPanel != null) levelSelectPanel.SetActive(false);
    }

    private void ShowLevelSelect()
    {
        if (titlePanel != null) titlePanel.SetActive(false);
        if (levelSelectPanel != null) levelSelectPanel.SetActive(true);
    }

    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}