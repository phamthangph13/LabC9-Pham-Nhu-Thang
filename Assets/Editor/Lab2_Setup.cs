using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

/// <summary>
/// Lab 2 - Lab2_MenuUI fields: infoText (Text), playButton (Button)
/// Lab 2 - Lab2_GameUI fields: infoText (Text), addScoreButton, loseLifeButton, nextLevelButton, backButton (all Button)
/// </summary>
public class Lab2_Setup
{
    [MenuItem("LabC9/Lab 2 - DontDestroyOnLoad/Tạo GameManager")]
    static void CreateGameManager()
    {
        if (Object.FindFirstObjectByType<GameManager>() != null)
        {
            Debug.LogWarning("[Lab2] GameManager already exists!");
            return;
        }
        GameObject go = new GameObject("GameManager");
        go.AddComponent<GameManager>();
        LabSetupHelper.MarkDirty();
        Debug.Log("[Lab2] GameManager created!");
    }

    [MenuItem("LabC9/Lab 2 - DontDestroyOnLoad/Tạo Menu UI")]
    static void SetupMenuUI()
    {
        Canvas canvas = LabSetupHelper.GetOrCreateCanvas();
        Transform p = canvas.transform;

        LabSetupHelper.CreateText(p, "TitleText", "=== LAB 2: MENU (DontDestroy) ===", new Vector2(0, 200), new Vector2(500, 50));

        var infoGo = LabSetupHelper.CreateText(p, "InfoText", "Waiting for GameManager...", new Vector2(0, 50), new Vector2(400, 200));
        var playGo = LabSetupHelper.CreateButton(p, "PlayButton", "PLAY", new Vector2(0, -120), new Vector2(200, 50));

        Lab2_MenuUI ui = canvas.gameObject.GetComponent<Lab2_MenuUI>();
        if (ui == null) ui = canvas.gameObject.AddComponent<Lab2_MenuUI>();

        ui.infoText = infoGo.GetComponent<Text>();
        ui.playButton = playGo.GetComponent<Button>();

        LabSetupHelper.MarkDirty();
        Debug.Log("[Lab2] Menu UI setup done!");
    }

    [MenuItem("LabC9/Lab 2 - DontDestroyOnLoad/Tạo Game UI")]
    static void SetupGameUI()
    {
        Canvas canvas = LabSetupHelper.GetOrCreateCanvas();
        Transform p = canvas.transform;

        LabSetupHelper.CreateText(p, "TitleText", "=== LAB 2: GAME (DontDestroy) ===", new Vector2(0, 200), new Vector2(500, 50));

        var infoGo = LabSetupHelper.CreateText(p, "InfoText", "Waiting...", new Vector2(0, 60), new Vector2(400, 200));
        var addGo = LabSetupHelper.CreateButton(p, "AddScoreButton", "+10 Score", new Vector2(-120, -100), new Vector2(150, 40));
        var loseGo = LabSetupHelper.CreateButton(p, "LoseLifeButton", "Lose Life", new Vector2(40, -100), new Vector2(150, 40));
        var nextGo = LabSetupHelper.CreateButton(p, "NextLevelButton", "Next Level", new Vector2(-120, -160), new Vector2(150, 40));
        var backGo = LabSetupHelper.CreateButton(p, "BackButton", "Back to Menu", new Vector2(40, -160), new Vector2(150, 40));

        Lab2_GameUI ui = canvas.gameObject.GetComponent<Lab2_GameUI>();
        if (ui == null) ui = canvas.gameObject.AddComponent<Lab2_GameUI>();

        ui.infoText = infoGo.GetComponent<Text>();
        ui.addScoreButton = addGo.GetComponent<Button>();
        ui.loseLifeButton = loseGo.GetComponent<Button>();
        ui.nextLevelButton = nextGo.GetComponent<Button>();
        ui.backButton = backGo.GetComponent<Button>();

        LabSetupHelper.MarkDirty();
        Debug.Log("[Lab2] Game UI setup done!");
    }
}
