using UnityEngine;

/// <summary>
/// Lab 5 - ScriptableObject chứa thông số cấu hình game.
/// Tạo asset: Right-click > Create > Game Config
/// </summary>
[CreateAssetMenu(fileName = "GameConfig", menuName = "Game/Game Config", order = 1)]
public class GameConfig : ScriptableObject
{
    [Header("Player Settings")]
    public string defaultPlayerName = "Hero";
    public int startingLives = 3;
    public int maxLives = 5;
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    [Header("Game Settings")]
    public int maxLevel = 10;
    public float levelTimeLimit = 120f; // seconds
    public int scorePerCoin = 10;
    public int scorePerEnemy = 50;
    public int bonusScorePerLevel = 100;

    [Header("Difficulty")]
    [Range(0.5f, 3f)]
    public float difficultyMultiplier = 1f;
    public float enemySpeedBase = 3f;
    public int enemiesPerLevel = 5;

    [Header("Audio")]
    [Range(0f, 1f)]
    public float musicVolume = 0.7f;
    [Range(0f, 1f)]
    public float sfxVolume = 1f;

    [Header("Colors")]
    public Color playerColor = Color.blue;
    public Color enemyColor = Color.red;
    public Color coinColor = Color.yellow;

    // === Computed Properties ===

    /// <summary>
    /// Tốc độ enemy dựa trên difficulty
    /// </summary>
    public float GetEnemySpeed()
    {
        return enemySpeedBase * difficultyMultiplier;
    }

    /// <summary>
    /// Số enemy cho level cụ thể
    /// </summary>
    public int GetEnemiesForLevel(int level)
    {
        return enemiesPerLevel + (level - 1) * 2;
    }

    /// <summary>
    /// Tổng điểm cần để pass một level
    /// </summary>
    public int GetScoreToPassLevel(int level)
    {
        return (scorePerCoin * 5 + scorePerEnemy * GetEnemiesForLevel(level)) / 2;
    }
}
