using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Lab 2 - UI cho scene Menu, sử dụng GameManager (DontDestroyOnLoad).
/// </summary>
public class Lab2_MenuUI : MonoBehaviour
{
    public Text infoText;
    public Button playButton;

    void Start()
    {
        if (playButton != null)
            playButton.onClick.AddListener(() => SceneManager.LoadScene("Game"));

        UpdateInfo();
    }

    void Update()
    {
        UpdateInfo();
    }

    void UpdateInfo()
    {
        if (infoText != null && GameManager.Instance != null)
        {
            infoText.text = $"=== GameManager Info ===\n" +
                            $"Player: {GameManager.Instance.playerName}\n" +
                            $"Level: {GameManager.Instance.currentLevel}\n" +
                            $"Score: {GameManager.Instance.totalScore}\n" +
                            $"Lives: {GameManager.Instance.lives}\n" +
                            $"Play Time: {GameManager.Instance.GetPlayTimeFormatted()}\n" +
                            $"(Object này tồn tại xuyên scene!)";
        }
    }
}
