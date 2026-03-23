using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Lab 2 - UI cho scene Game, sử dụng GameManager.Instance.
/// </summary>
public class Lab2_GameUI : MonoBehaviour
{
    public Text infoText;
    public Button addScoreButton;
    public Button loseLifeButton;
    public Button nextLevelButton;
    public Button backButton;

    void Start()
    {
        if (addScoreButton != null)
            addScoreButton.onClick.AddListener(() => GameManager.Instance?.AddScore(10));

        if (loseLifeButton != null)
            loseLifeButton.onClick.AddListener(() => GameManager.Instance?.LoseLife());

        if (nextLevelButton != null)
            nextLevelButton.onClick.AddListener(() => GameManager.Instance?.NextLevel());

        if (backButton != null)
            backButton.onClick.AddListener(() => SceneManager.LoadScene("Menu"));
    }

    void Update()
    {
        if (infoText != null && GameManager.Instance != null)
        {
            infoText.text = $"=== GAME SCENE ===\n" +
                            $"Level: {GameManager.Instance.currentLevel}\n" +
                            $"Score: {GameManager.Instance.totalScore}\n" +
                            $"Lives: {GameManager.Instance.lives}\n" +
                            $"Time: {GameManager.Instance.GetPlayTimeFormatted()}";
        }
    }
}
