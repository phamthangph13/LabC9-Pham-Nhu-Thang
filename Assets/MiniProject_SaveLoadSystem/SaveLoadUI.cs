using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Mini Project - UI cho hệ thống Save/Load.
/// Gắn vào Canvas chính.
/// </summary>
public class SaveLoadUI : MonoBehaviour
{
    [Header("Player Info")]
    public InputField playerNameInput;
    public Text currentInfoText;

    [Header("Slot Buttons - Save")]
    public Button saveSlot1Button;
    public Button saveSlot2Button;
    public Button saveSlot3Button;

    [Header("Slot Buttons - Load")]
    public Button loadSlot1Button;
    public Button loadSlot2Button;
    public Button loadSlot3Button;

    [Header("Slot Info Texts")]
    public Text slot1InfoText;
    public Text slot2InfoText;
    public Text slot3InfoText;

    [Header("Action Buttons")]
    public Button addScoreButton;
    public Button nextLevelButton;
    public Button newGameButton;
    public Button deleteAllButton;

    [Header("Status")]
    public Text statusText;

    void Start()
    {
        // Save buttons
        if (saveSlot1Button != null) saveSlot1Button.onClick.AddListener(() => SaveToSlot(1));
        if (saveSlot2Button != null) saveSlot2Button.onClick.AddListener(() => SaveToSlot(2));
        if (saveSlot3Button != null) saveSlot3Button.onClick.AddListener(() => SaveToSlot(3));

        // Load buttons
        if (loadSlot1Button != null) loadSlot1Button.onClick.AddListener(() => LoadFromSlot(1));
        if (loadSlot2Button != null) loadSlot2Button.onClick.AddListener(() => LoadFromSlot(2));
        if (loadSlot3Button != null) loadSlot3Button.onClick.AddListener(() => LoadFromSlot(3));

        // Action buttons
        if (addScoreButton != null)
            addScoreButton.onClick.AddListener(OnAddScore);
        if (nextLevelButton != null)
            nextLevelButton.onClick.AddListener(OnNextLevel);
        if (newGameButton != null)
            newGameButton.onClick.AddListener(OnNewGame);
        if (deleteAllButton != null)
            deleteAllButton.onClick.AddListener(OnDeleteAll);

        RefreshUI();
        SetStatus("🎮 Hệ thống Save/Load sẵn sàng!");
    }

    void Update()
    {
        // Cập nhật thời gian chơi
        if (SaveLoadManager.Instance != null)
        {
            SaveLoadManager.Instance.UpdatePlayTime();
            UpdateCurrentInfo();
        }
    }

    // === Save/Load Actions ===

    void SaveToSlot(int slot)
    {
        var mgr = SaveLoadManager.Instance;
        if (mgr == null) return;

        // Cập nhật tên từ input
        if (playerNameInput != null && !string.IsNullOrEmpty(playerNameInput.text))
            mgr.currentData.playerName = playerNameInput.text;

        bool success = mgr.Save(slot);
        if (success)
            SetStatus($"✅ Đã lưu vào Slot {slot}!");
        else
            SetStatus($"❌ Lỗi khi lưu Slot {slot}!");

        RefreshSlotInfo();
    }

    void LoadFromSlot(int slot)
    {
        var mgr = SaveLoadManager.Instance;
        if (mgr == null) return;

        bool success = mgr.Load(slot);
        if (success)
        {
            SetStatus($"📂 Đã load Slot {slot}: {mgr.currentData.playerName} - Level {mgr.currentData.currentLevel}");
            if (playerNameInput != null)
                playerNameInput.text = mgr.currentData.playerName;
        }
        else
        {
            SetStatus($"⚠️ Slot {slot} trống!");
        }

        RefreshUI();
    }

    // === Game Actions ===

    void OnAddScore()
    {
        if (SaveLoadManager.Instance != null)
        {
            SaveLoadManager.Instance.AddScore(100);
            SetStatus($"🎯 +100 điểm! Tổng: {SaveLoadManager.Instance.currentData.totalScore}");
            UpdateCurrentInfo();
        }
    }

    void OnNextLevel()
    {
        if (SaveLoadManager.Instance != null)
        {
            var data = SaveLoadManager.Instance.currentData;
            data.currentLevel++;
            SetStatus($"⬆️ Level Up! Now Level {data.currentLevel}");
            UpdateCurrentInfo();
        }
    }

    void OnNewGame()
    {
        string name = playerNameInput != null ? playerNameInput.text : "Player";
        SaveLoadManager.Instance?.NewGame(name);
        SetStatus("🎮 New Game Started!");
        RefreshUI();
    }

    void OnDeleteAll()
    {
        SaveLoadManager.Instance?.DeleteAllSaves();
        SetStatus("🗑️ Tất cả save đã bị xóa!");
        RefreshSlotInfo();
    }

    // === UI Update ===

    void RefreshUI()
    {
        UpdateCurrentInfo();
        RefreshSlotInfo();
    }

    void UpdateCurrentInfo()
    {
        if (currentInfoText != null && SaveLoadManager.Instance != null)
        {
            var d = SaveLoadManager.Instance.currentData;
            currentInfoText.text =
                $"=== Current Game State ===\n" +
                $"Player: {d.playerName}\n" +
                $"Level: {d.currentLevel}\n" +
                $"Score: {d.totalScore}\n" +
                $"High Score: {d.highScore}\n" +
                $"Time Played: {SaveLoadManager.FormatTime(d.timePlayed)}\n" +
                $"Deaths: {d.totalDeaths}";
        }
    }

    void RefreshSlotInfo()
    {
        var mgr = SaveLoadManager.Instance;
        if (mgr == null) return;

        if (slot1InfoText != null) slot1InfoText.text = mgr.GetSlotInfo(1);
        if (slot2InfoText != null) slot2InfoText.text = mgr.GetSlotInfo(2);
        if (slot3InfoText != null) slot3InfoText.text = mgr.GetSlotInfo(3);
    }

    void SetStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }
}
