using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Lab 4 - Demo JsonUtility.ToJson() và FromJson().
/// Gắn vào Canvas.
/// </summary>
public class JsonDemo : MonoBehaviour
{
    [Header("UI References")]
    public Text jsonOutputText;
    public Text dataInfoText;
    public Text statusText;
    public InputField nameInput;
    public Button serializeButton;
    public Button deserializeButton;
    public Button prettyPrintButton;
    public Button complexButton;

    private string lastJsonString = "";
    private PlayerData currentData;

    void Start()
    {
        currentData = new PlayerData("Minh", 5, 1500, 123.4f);

        if (serializeButton != null)
            serializeButton.onClick.AddListener(OnSerialize);
        if (deserializeButton != null)
            deserializeButton.onClick.AddListener(OnDeserialize);
        if (prettyPrintButton != null)
            prettyPrintButton.onClick.AddListener(OnPrettyPrint);
        if (complexButton != null)
            complexButton.onClick.AddListener(OnComplexData);

        UpdateDataInfo();
        SetStatus("Sẵn sàng! Nhấn các nút để test JSON Serialization.");
    }

    /// <summary>
    /// Chuyển object → JSON string (Serialize)
    /// </summary>
    void OnSerialize()
    {
        // Cập nhật tên nếu có input
        if (nameInput != null && !string.IsNullOrEmpty(nameInput.text))
            currentData.playerName = nameInput.text;

        // === CORE: Object → JSON ===
        lastJsonString = JsonUtility.ToJson(currentData);

        ShowJson(lastJsonString);
        SetStatus("✅ Serialize thành công! Object → JSON string");
        Debug.Log("[JSON] Serialize: " + lastJsonString);
    }

    /// <summary>
    /// Chuyển JSON string → object (Deserialize)
    /// </summary>
    void OnDeserialize()
    {
        if (string.IsNullOrEmpty(lastJsonString))
        {
            SetStatus("⚠️ Chưa có JSON string! Hãy Serialize trước.");
            return;
        }

        // === CORE: JSON → Object ===
        currentData = JsonUtility.FromJson<PlayerData>(lastJsonString);

        UpdateDataInfo();
        SetStatus($"✅ Deserialize thành công! JSON → Object: {currentData}");
        Debug.Log("[JSON] Deserialize: " + currentData);
    }

    /// <summary>
    /// Pretty Print JSON (dễ đọc hơn)
    /// </summary>
    void OnPrettyPrint()
    {
        // ToJson(obj, prettyPrint: true) - thêm xuống dòng và thụt lề
        string prettyJson = JsonUtility.ToJson(currentData, true);

        ShowJson(prettyJson);
        SetStatus("✅ Pretty Print JSON (prettyPrint = true)");
        Debug.Log("[JSON] Pretty:\n" + prettyJson);
    }

    /// <summary>
    /// Demo với dữ liệu phức tạp (có array và nested object)
    /// </summary>
    void OnComplexData()
    {
        // Tạo dữ liệu phức tạp
        currentData = new PlayerData("Hero", 10, 9999, 3600f);
        currentData.unlockedLevels = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        currentData.inventory = new InventoryItem[]
        {
            new InventoryItem("Excalibur", 1, "weapon"),
            new InventoryItem("Health Potion", 5, "potion"),
            new InventoryItem("Dragon Armor", 1, "armor"),
            new InventoryItem("Magic Scroll", 3, "potion")
        };

        // Serialize
        lastJsonString = JsonUtility.ToJson(currentData, true);
        ShowJson(lastJsonString);
        UpdateDataInfo();
        SetStatus("✅ Tạo dữ liệu phức tạp với inventory và levels!");
    }

    // === UI Helpers ===

    void ShowJson(string json)
    {
        if (jsonOutputText != null)
            jsonOutputText.text = json;
    }

    void UpdateDataInfo()
    {
        if (dataInfoText != null && currentData != null)
        {
            dataInfoText.text = $"Name: {currentData.playerName}\n" +
                               $"Level: {currentData.level}\n" +
                               $"Score: {currentData.score}\n" +
                               $"Time: {currentData.playTime:F1}s\n" +
                               $"Unlocked: {currentData.unlockedLevels?.Length ?? 0} levels\n" +
                               $"Items: {currentData.inventory?.Length ?? 0}";
        }
    }

    void SetStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }
}
