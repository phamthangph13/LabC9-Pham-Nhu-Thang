using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Lab 1 - Gắn vào Canvas trong scene "Menu".
/// Gồm InputField tên, Slider chọn level, Button Play.
/// </summary>
public class MenuScene : MonoBehaviour
{
    [Header("UI References")]
    public InputField nameInput;
    public Slider levelSlider;
    public Text levelText;
    public Button playButton;

    void Start()
    {
        // Gán giá trị mặc định
        if (nameInput != null)
            nameInput.text = GameData.PlayerName;

        if (levelSlider != null)
        {
            levelSlider.minValue = 1;
            levelSlider.maxValue = 10;
            levelSlider.wholeNumbers = true;
            levelSlider.value = GameData.SelectedLevel;
            levelSlider.onValueChanged.AddListener(OnLevelChanged);
        }

        if (playButton != null)
            playButton.onClick.AddListener(OnPlayClicked);

        UpdateLevelText();
    }

    void OnLevelChanged(float value)
    {
        UpdateLevelText();
    }

    void UpdateLevelText()
    {
        if (levelText != null)
            levelText.text = "Level: " + (int)levelSlider.value;
    }

    void OnPlayClicked()
    {
        // Lưu dữ liệu vào static class
        GameData.PlayerName = nameInput != null ? nameInput.text : "Player";
        GameData.SelectedLevel = levelSlider != null ? (int)levelSlider.value : 1;
        GameData.Score = 0;

        Debug.Log($"[Menu] Chuyển sang Game - Player: {GameData.PlayerName}, Level: {GameData.SelectedLevel}");

        // Chuyển scene
        SceneManager.LoadScene("Game");
    }
}
