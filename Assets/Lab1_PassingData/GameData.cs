using UnityEngine;

/// <summary>
/// Lab 1 - Static class để truyền dữ liệu giữa các scene.
/// Không cần gắn vào GameObject.
/// </summary>
public static class GameData
{
    public static string PlayerName = "Player";
    public static int SelectedLevel = 1;
    public static int Score = 0;
    public static float Volume = 1f;
}
