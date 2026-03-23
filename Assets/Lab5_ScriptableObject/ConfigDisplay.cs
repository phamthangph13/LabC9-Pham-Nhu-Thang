using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Lab 5 - Đọc thông số từ ScriptableObject và hiển thị lên UI.
/// Gắn vào Canvas, kéo GameConfig asset vào trường gameConfig.
/// </summary>
public class ConfigDisplay : MonoBehaviour
{
    [Header("ScriptableObject Reference")]
    [Tooltip("Kéo file GameConfig.asset vào đây")]
    public GameConfig gameConfig;

    [Header("UI References")]
    public Text configInfoText;
    public Text levelInfoText;
    public Slider difficultySlider;
    public Text difficultyText;

    void Start()
    {
        if (gameConfig == null)
        {
            Debug.LogError("[ScriptableObject] Chưa gán GameConfig! Kéo asset vào Inspector.");
            return;
        }

        // Hiển thị thông tin từ ScriptableObject
        DisplayConfig();

        // Setup slider thay đổi difficulty
        if (difficultySlider != null)
        {
            difficultySlider.minValue = 0.5f;
            difficultySlider.maxValue = 3f;
            difficultySlider.value = gameConfig.difficultyMultiplier;
            difficultySlider.onValueChanged.AddListener(OnDifficultyChanged);
        }
    }

    void DisplayConfig()
    {
        if (configInfoText != null)
        {
            configInfoText.text =
                $"=== GAME CONFIG (ScriptableObject) ===\n\n" +
                $"--- Player ---\n" +
                $"Default Name: {gameConfig.defaultPlayerName}\n" +
                $"Starting Lives: {gameConfig.startingLives}\n" +
                $"Max Lives: {gameConfig.maxLives}\n" +
                $"Move Speed: {gameConfig.moveSpeed}\n" +
                $"Jump Force: {gameConfig.jumpForce}\n\n" +
                $"--- Game ---\n" +
                $"Max Level: {gameConfig.maxLevel}\n" +
                $"Time Limit: {gameConfig.levelTimeLimit}s\n" +
                $"Score/Coin: {gameConfig.scorePerCoin}\n" +
                $"Score/Enemy: {gameConfig.scorePerEnemy}\n\n" +
                $"--- Audio ---\n" +
                $"Music: {gameConfig.musicVolume * 100:F0}%\n" +
                $"SFX: {gameConfig.sfxVolume * 100:F0}%";
        }

        UpdateLevelInfo();
    }

    void OnDifficultyChanged(float value)
    {
        // Thay đổi giá trị trong ScriptableObject (runtime only)
        gameConfig.difficultyMultiplier = value;

        if (difficultyText != null)
            difficultyText.text = $"Difficulty: {value:F1}x";

        UpdateLevelInfo();
    }

    void UpdateLevelInfo()
    {
        if (levelInfoText != null)
        {
            string info = $"--- Level Details (Difficulty: {gameConfig.difficultyMultiplier:F1}x) ---\n";
            info += $"Enemy Speed: {gameConfig.GetEnemySpeed():F1}\n\n";

            for (int lv = 1; lv <= Mathf.Min(5, gameConfig.maxLevel); lv++)
            {
                info += $"Level {lv}: {gameConfig.GetEnemiesForLevel(lv)} enemies, " +
                        $"need {gameConfig.GetScoreToPassLevel(lv)} pts\n";
            }

            levelInfoText.text = info;
        }
    }
}
