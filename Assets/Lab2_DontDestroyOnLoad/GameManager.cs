using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Lab 2 - Singleton GameManager dùng DontDestroyOnLoad.
/// Gắn vào một Empty GameObject tên "GameManager" trong scene đầu tiên.
/// Object này sẽ tồn tại xuyên suốt tất cả scene.
/// </summary>
public class GameManager : MonoBehaviour
{
    // Singleton instance
    public static GameManager Instance { get; private set; }

    [Header("Game State")]
    public string playerName = "Player";
    public int currentLevel = 1;
    public int totalScore = 0;
    public int lives = 3;
    public float playTime = 0f;

    void Awake()
    {
        // Singleton pattern - chỉ giữ 1 instance duy nhất
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // <-- Giữ object khi chuyển scene
            Debug.Log("[GameManager] Đã tạo và đánh dấu DontDestroyOnLoad");
        }
        else
        {
            Debug.Log("[GameManager] Instance đã tồn tại, hủy bản sao");
            Destroy(gameObject);
        }
    }

    void Update()
    {
        // Đếm thời gian chơi
        playTime += Time.deltaTime;
    }

    // === Các phương thức quản lý game ===

    public void AddScore(int amount)
    {
        totalScore += amount;
        Debug.Log($"[GameManager] Score: {totalScore}");
    }

    public void LoseLife()
    {
        lives--;
        Debug.Log($"[GameManager] Lives còn lại: {lives}");

        if (lives <= 0)
        {
            Debug.Log("[GameManager] GAME OVER!");
            ResetGame();
        }
    }

    public void NextLevel()
    {
        currentLevel++;
        Debug.Log($"[GameManager] Chuyển sang Level {currentLevel}");
    }

    public void ResetGame()
    {
        totalScore = 0;
        lives = 3;
        currentLevel = 1;
        playTime = 0f;
        Debug.Log("[GameManager] Đã reset game");
    }

    public void LoadScene(string sceneName)
    {
        Debug.Log($"[GameManager] Loading scene: {sceneName}");
        SceneManager.LoadScene(sceneName);
    }

    public string GetPlayTimeFormatted()
    {
        int minutes = Mathf.FloorToInt(playTime / 60f);
        int seconds = Mathf.FloorToInt(playTime % 60f);
        return $"{minutes:00}:{seconds:00}";
    }
}
