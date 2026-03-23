using UnityEngine;
using UnityEngine.UI;
using System.IO;

/// <summary>
/// Lab 6 - Lưu file save game dùng System.IO và Application.persistentDataPath.
/// Gắn vào Canvas.
/// </summary>
public class FileSaveSystem : MonoBehaviour
{
    [Header("UI References")]
    public Text filePathText;
    public Text fileContentText;
    public Text statusText;
    public InputField playerNameInput;
    public InputField scoreInput;
    public Button saveButton;
    public Button loadButton;
    public Button deleteButton;
    public Button showPathButton;

    private string saveFileName = "savegame.json";

    /// <summary>
    /// Đường dẫn đầy đủ đến file save.
    /// Application.persistentDataPath là thư mục an toàn trên mọi platform.
    /// </summary>
    private string SaveFilePath
    {
        get { return Path.Combine(Application.persistentDataPath, saveFileName); }
    }

    void Start()
    {
        if (saveButton != null)
            saveButton.onClick.AddListener(OnSave);
        if (loadButton != null)
            loadButton.onClick.AddListener(OnLoad);
        if (deleteButton != null)
            deleteButton.onClick.AddListener(OnDelete);
        if (showPathButton != null)
            showPathButton.onClick.AddListener(OnShowPath);

        // Hiển thị đường dẫn
        ShowPath();
        SetStatus("Sẵn sàng! File sẽ lưu tại persistentDataPath.");
    }

    /// <summary>
    /// Lưu dữ liệu ra file JSON
    /// </summary>
    void OnSave()
    {
        // Tạo dữ liệu
        PlayerData data = new PlayerData();
        data.playerName = playerNameInput != null ? playerNameInput.text : "Player";
        data.score = 0;
        if (scoreInput != null && int.TryParse(scoreInput.text, out int sc))
            data.score = sc;
        data.level = Random.Range(1, 11);
        data.playTime = Time.time;

        // Chuyển thành JSON
        string json = JsonUtility.ToJson(data, true);

        // === CORE: Ghi file ===
        File.WriteAllText(SaveFilePath, json);

        ShowFileContent(json);
        SetStatus($"✅ Đã lưu file: {saveFileName}\nPath: {SaveFilePath}");
        Debug.Log($"[File] SAVED to: {SaveFilePath}\n{json}");
    }

    /// <summary>
    /// Đọc dữ liệu từ file
    /// </summary>
    void OnLoad()
    {
        // === Kiểm tra file tồn tại ===
        if (!File.Exists(SaveFilePath))
        {
            SetStatus("⚠️ File save không tồn tại! Hãy Save trước.");
            return;
        }

        // === CORE: Đọc file ===
        string json = File.ReadAllText(SaveFilePath);

        // Parse JSON thành object
        PlayerData data = JsonUtility.FromJson<PlayerData>(json);

        // Hiển thị
        ShowFileContent(json);

        // Cập nhật UI
        if (playerNameInput != null)
            playerNameInput.text = data.playerName;
        if (scoreInput != null)
            scoreInput.text = data.score.ToString();

        SetStatus($"📂 Đã load file thành công!\n{data}");
        Debug.Log($"[File] LOADED: {data}");
    }

    /// <summary>
    /// Xóa file save
    /// </summary>
    void OnDelete()
    {
        if (File.Exists(SaveFilePath))
        {
            // === CORE: Xóa file ===
            File.Delete(SaveFilePath);
            ShowFileContent("(File đã bị xóa)");
            SetStatus("🗑️ Đã xóa file save!");
            Debug.Log("[File] DELETED: " + SaveFilePath);
        }
        else
        {
            SetStatus("File không tồn tại.");
        }
    }

    /// <summary>
    /// Hiển thị đường dẫn file
    /// </summary>
    void OnShowPath()
    {
        ShowPath();
    }

    void ShowPath()
    {
        if (filePathText != null)
        {
            filePathText.text =
                $"persistentDataPath:\n{Application.persistentDataPath}\n\n" +
                $"dataPath:\n{Application.dataPath}\n\n" +
                $"Save File:\n{SaveFilePath}\n\n" +
                $"File exists: {File.Exists(SaveFilePath)}";
        }
    }

    void ShowFileContent(string content)
    {
        if (fileContentText != null)
            fileContentText.text = content;
    }

    void SetStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }
}
