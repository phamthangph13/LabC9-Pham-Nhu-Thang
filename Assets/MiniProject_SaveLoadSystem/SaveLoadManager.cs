using UnityEngine;
using System.IO;

/// <summary>
/// Mini Project - Dữ liệu save game.
/// </summary>
[System.Serializable]
public class SaveData
{
    public string playerName;
    public int currentLevel;
    public int totalScore;
    public float timePlayed;       // tổng thời gian chơi (seconds)
    public string lastSaveDate;    // ngày giờ lưu
    public int saveSlot;           // slot lưu (1, 2, 3)

    // Settings
    public float musicVolume;
    public float sfxVolume;
    public bool fullscreen;

    // Progress
    public int[] completedLevels;
    public int highScore;
    public int totalDeaths;

    public SaveData()
    {
        playerName = "Player";
        currentLevel = 1;
        totalScore = 0;
        timePlayed = 0f;
        lastSaveDate = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        saveSlot = 1;
        musicVolume = 0.7f;
        sfxVolume = 1f;
        fullscreen = true;
        completedLevels = new int[0];
        highScore = 0;
        totalDeaths = 0;
    }
}

/// <summary>
/// Mini Project - Hệ thống Save/Load hoàn chỉnh.
/// Singleton, gọi SaveLoadManager.Instance.Save() / .Load() từ bất kỳ đâu.
/// </summary>
public class SaveLoadManager : MonoBehaviour
{
    public static SaveLoadManager Instance { get; private set; }

    [Header("Current Save Data")]
    public SaveData currentData = new SaveData();

    [Header("Settings")]
    public int maxSaveSlots = 3;
    public bool useEncryption = false; // có thể mở rộng thêm mã hóa

    private const string SAVE_FILE_PREFIX = "save_slot_";
    private const string SAVE_FILE_EXTENSION = ".json";

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("[SaveLoad] Manager initialized");
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // ==========================================
    //  SAVE METHODS
    // ==========================================

    /// <summary>
    /// Lưu game vào slot cụ thể
    /// </summary>
    public bool Save(int slot = 1)
    {
        if (slot < 1 || slot > maxSaveSlots)
        {
            Debug.LogError($"[SaveLoad] Slot {slot} không hợp lệ! (1-{maxSaveSlots})");
            return false;
        }

        try
        {
            // Cập nhật thông tin save
            currentData.saveSlot = slot;
            currentData.lastSaveDate = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            // Serialize
            string json = JsonUtility.ToJson(currentData, true);

            // Ghi file
            string path = GetSavePath(slot);
            File.WriteAllText(path, json);

            Debug.Log($"[SaveLoad] ✅ SAVED slot {slot}: {path}");
            Debug.Log($"[SaveLoad] Data: Level={currentData.currentLevel}, Score={currentData.totalScore}, Time={FormatTime(currentData.timePlayed)}");
            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[SaveLoad] ❌ Save failed: {e.Message}");
            return false;
        }
    }

    // ==========================================
    //  LOAD METHODS
    // ==========================================

    /// <summary>
    /// Load game từ slot cụ thể
    /// </summary>
    public bool Load(int slot = 1)
    {
        string path = GetSavePath(slot);

        if (!File.Exists(path))
        {
            Debug.LogWarning($"[SaveLoad] ⚠️ Slot {slot} trống - không tìm thấy file");
            return false;
        }

        try
        {
            string json = File.ReadAllText(path);
            currentData = JsonUtility.FromJson<SaveData>(json);

            Debug.Log($"[SaveLoad] ✅ LOADED slot {slot}: Level={currentData.currentLevel}, Score={currentData.totalScore}");
            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[SaveLoad] ❌ Load failed: {e.Message}");
            return false;
        }
    }

    // ==========================================
    //  DELETE / UTILITY METHODS
    // ==========================================

    /// <summary>
    /// Xóa file save của một slot
    /// </summary>
    public bool DeleteSave(int slot)
    {
        string path = GetSavePath(slot);
        if (File.Exists(path))
        {
            File.Delete(path);
            Debug.Log($"[SaveLoad] 🗑️ Deleted slot {slot}");
            return true;
        }
        return false;
    }

    /// <summary>
    /// Kiểm tra slot có dữ liệu không
    /// </summary>
    public bool HasSaveData(int slot)
    {
        return File.Exists(GetSavePath(slot));
    }

    /// <summary>
    /// Lấy thông tin tóm tắt của một save slot (để hiển thị trên UI)
    /// </summary>
    public string GetSlotInfo(int slot)
    {
        string path = GetSavePath(slot);
        if (!File.Exists(path))
            return $"Slot {slot}: [Trống]";

        try
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            return $"Slot {slot}: {data.playerName} | Lv.{data.currentLevel} | " +
                   $"Score: {data.totalScore} | {FormatTime(data.timePlayed)} | {data.lastSaveDate}";
        }
        catch
        {
            return $"Slot {slot}: [Lỗi đọc file]";
        }
    }

    /// <summary>
    /// Xóa tất cả save
    /// </summary>
    public void DeleteAllSaves()
    {
        for (int i = 1; i <= maxSaveSlots; i++)
        {
            DeleteSave(i);
        }
        Debug.Log("[SaveLoad] 🗑️ Đã xóa tất cả save!");
    }

    /// <summary>
    /// Tạo dữ liệu mới (New Game)
    /// </summary>
    public void NewGame(string playerName = "Player")
    {
        currentData = new SaveData();
        currentData.playerName = playerName;
        Debug.Log($"[SaveLoad] 🎮 New Game: {playerName}");
    }

    // ==========================================
    //  GAMEPLAY UPDATE METHODS
    // ==========================================

    /// <summary>
    /// Cập nhật thời gian chơi (gọi trong Update)
    /// </summary>
    public void UpdatePlayTime()
    {
        currentData.timePlayed += Time.deltaTime;
    }

    /// <summary>
    /// Thêm điểm
    /// </summary>
    public void AddScore(int amount)
    {
        currentData.totalScore += amount;
        if (currentData.totalScore > currentData.highScore)
            currentData.highScore = currentData.totalScore;
    }

    /// <summary>
    /// Chuyển level
    /// </summary>
    public void SetLevel(int level)
    {
        currentData.currentLevel = level;
    }

    // ==========================================
    //  HELPER METHODS
    // ==========================================

    private string GetSavePath(int slot)
    {
        return Path.Combine(Application.persistentDataPath,
            SAVE_FILE_PREFIX + slot + SAVE_FILE_EXTENSION);
    }

    public static string FormatTime(float seconds)
    {
        int hrs = Mathf.FloorToInt(seconds / 3600f);
        int mins = Mathf.FloorToInt((seconds % 3600f) / 60f);
        int secs = Mathf.FloorToInt(seconds % 60f);

        if (hrs > 0)
            return $"{hrs:00}:{mins:00}:{secs:00}";
        return $"{mins:00}:{secs:00}";
    }
}
