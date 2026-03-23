using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Lab 1 - Gắn vào Canvas trong scene "Game".
/// Hiển thị dữ liệu nhận từ MenuScene qua GameData (static).
/// </summary>
public class GameScene : MonoBehaviour
{
    [Header("UI References")]
    public Text playerNameText;
    public Text levelText;
    public Text scoreText;
    public Button addScoreButton;
    public Button backButton;

    void Start()
    {
        // Đọc dữ liệu từ static class
        Debug.Log($"[Game] Nhận dữ liệu - Player: {GameData.PlayerName}, Level: {GameData.SelectedLevel}");

        UpdateUI();

        if (addScoreButton != null)
            addScoreButton.onClick.AddListener(OnAddScore);

        if (backButton != null)
            backButton.onClick.AddListener(OnBackToMenu);
    }

    void OnAddScore()
    {
        GameData.Score += 10;
        UpdateUI();
        Debug.Log($"[Game] Score: {GameData.Score}");
    }

    void OnBackToMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    void UpdateUI()
    {
        if (playerNameText != null)
            playerNameText.text = "Player: " + GameData.PlayerName;
        if (levelText != null)
            levelText.text = "Level: " + GameData.SelectedLevel;
        if (scoreText != null)
            scoreText.text = "Score: " + GameData.Score;
    }
}
