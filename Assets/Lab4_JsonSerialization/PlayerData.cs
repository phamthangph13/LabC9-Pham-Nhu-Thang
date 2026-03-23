using UnityEngine;

/// <summary>
/// Lab 4 - Class dữ liệu Player để serialize thành JSON.
/// Phải dùng [System.Serializable] để JsonUtility hoạt động.
/// </summary>
[System.Serializable]
public class PlayerData
{
    public string playerName;
    public int level;
    public int score;
    public float playTime;
    public int[] unlockedLevels;
    public InventoryItem[] inventory;

    // Constructor mặc định
    public PlayerData()
    {
        playerName = "NewPlayer";
        level = 1;
        score = 0;
        playTime = 0f;
        unlockedLevels = new int[] { 1 };
        inventory = new InventoryItem[0];
    }

    // Constructor với tham số
    public PlayerData(string name, int lv, int sc, float time)
    {
        playerName = name;
        level = lv;
        score = sc;
        playTime = time;
        unlockedLevels = new int[] { 1 };
        inventory = new InventoryItem[0];
    }

    public override string ToString()
    {
        return $"[PlayerData] Name={playerName}, Level={level}, Score={score}, Time={playTime:F1}s";
    }
}

/// <summary>
/// Sub-class cho inventory item.
/// </summary>
[System.Serializable]
public class InventoryItem
{
    public string itemName;
    public int quantity;
    public string itemType; // "weapon", "potion", "armor"

    public InventoryItem(string name, int qty, string type)
    {
        itemName = name;
        quantity = qty;
        itemType = type;
    }
}
