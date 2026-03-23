using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Lab 3 - Dùng PlayerPrefs để lưu và đọc HighScore.
/// Gắn vào Canvas chứa các UI elements.
/// </summary>
public class HighScoreManager : MonoBehaviour
{
    [Header("UI References")]
    public Text currentScoreText;
    public Text highScoreText;
    public Text statusText;
    public InputField scoreInput;
    public Button addScoreButton;
    public Button saveButton;
    public Button loadButton;
    public Button resetButton;

    private int currentScore = 0;
    private int highScore = 0;

    // Key lưu trong PlayerPrefs
    private const string HIGH_SCORE_KEY = "HighScore";
    private const string PLAYER_NAME_KEY = "PlayerName";
    private const string PLAY_COUNT_KEY = "PlayCount";

    void Start()
    {
        // Load HighScore khi bắt đầu
        LoadHighScore();

        // Gán sự kiện cho buttons
        if (addScoreButton != null)
            addScoreButton.onClick.AddListener(OnAddScore);
        if (saveButton != null)
            saveButton.onClick.AddListener(OnSave);
        if (loadButton != null)
            loadButton.onClick.AddListener(OnLoad);
        if (resetButton != null)
            resetButton.onClick.AddListener(OnReset);

        UpdateUI();
        SetStatus("Sẵn sàng! HighScore đã được load từ PlayerPrefs.");
    }

    void OnAddScore()
    {
        // Thêm điểm ngẫu nhiên hoặc từ input
        int points = 10;
        if (scoreInput != null && int.TryParse(scoreInput.text, out int inputPoints))
        {
            points = inputPoints;
        }

        currentScore += points;
        Debug.Log($"[PlayerPrefs] Thêm {points} điểm. Current: {currentScore}");

        // Tự động cập nhật HighScore nếu vượt qua
        if (currentScore > highScore)
        {
            highScore = currentScore;
            SaveHighScore();
            SetStatus($"🎉 NEW HIGH SCORE: {highScore}! Đã tự động lưu.");
        }

        UpdateUI();
    }

    void OnSave()
    {
        SaveHighScore();
        SetStatus($"✅ Đã lưu HighScore = {highScore} vào PlayerPrefs");
    }

    void OnLoad()
    {
        LoadHighScore();
        UpdateUI();
        SetStatus($"📂 Đã load HighScore = {highScore} từ PlayerPrefs");
    }

    void OnReset()
    {
        // Xóa tất cả PlayerPrefs
        PlayerPrefs.DeleteKey(HIGH_SCORE_KEY);
        PlayerPrefs.DeleteKey(PLAYER_NAME_KEY);
        PlayerPrefs.DeleteKey(PLAY_COUNT_KEY);
        PlayerPrefs.Save();

        currentScore = 0;
        highScore = 0;
        UpdateUI();
        SetStatus("🗑️ Đã xóa tất cả PlayerPrefs!");
        Debug.Log("[PlayerPrefs] Đã xóa tất cả dữ liệu");
    }

    // === PlayerPrefs Core Methods ===

    void SaveHighScore()
    {
        // PlayerPrefs.SetInt - Lưu số nguyên
        PlayerPrefs.SetInt(HIGH_SCORE_KEY, highScore);

        // PlayerPrefs.SetString - Lưu chuỗi
        PlayerPrefs.SetString(PLAYER_NAME_KEY, "Player1");

        // PlayerPrefs.SetFloat - Lưu số thực
        int playCount = PlayerPrefs.GetInt(PLAY_COUNT_KEY, 0) + 1;
        PlayerPrefs.SetInt(PLAY_COUNT_KEY, playCount);

        // Ghi xuống disk (quan trọng!)
        PlayerPrefs.Save();

        Debug.Log($"[PlayerPrefs] SAVED - HighScore: {highScore}, PlayCount: {playCount}");
    }

    void LoadHighScore()
    {
        // PlayerPrefs.GetInt(key, defaultValue)
        highScore = PlayerPrefs.GetInt(HIGH_SCORE_KEY, 0);

        // PlayerPrefs.GetString
        string playerName = PlayerPrefs.GetString(PLAYER_NAME_KEY, "Unknown");

        // Kiểm tra key có tồn tại không
        bool hasHighScore = PlayerPrefs.HasKey(HIGH_SCORE_KEY);

        Debug.Log($"[PlayerPrefs] LOADED - HighScore: {highScore}, Player: {playerName}, HasKey: {hasHighScore}");
    }

    // === UI Helpers ===

    void UpdateUI()
    {
        if (currentScoreText != null)
            currentScoreText.text = $"Current Score: {currentScore}";
        if (highScoreText != null)
            highScoreText.text = $"High Score: {highScore}";
    }

    void SetStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
        Debug.Log(message);
    }
}
