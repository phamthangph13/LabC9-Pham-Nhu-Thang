using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

/// <summary>
/// MiniProject - SaveLoadUI fields:
///   playerNameInput (InputField), currentInfoText (Text)
///   saveSlot1Button..3, loadSlot1Button..3 (Button)
///   slot1InfoText..3 (Text)
///   addScoreButton, nextLevelButton, newGameButton, deleteAllButton (Button)
///   statusText (Text)
/// </summary>
public class MiniProject_Setup
{
    [MenuItem("LabC9/Mini Project - Save Load/Tạo SaveLoadManager")]
    static void CreateManager()
    {
        if (Object.FindFirstObjectByType<SaveLoadManager>() != null)
        {
            Debug.LogWarning("[MiniProject] SaveLoadManager already exists!");
            return;
        }
        GameObject go = new GameObject("SaveLoadManager");
        go.AddComponent<SaveLoadManager>();
        LabSetupHelper.MarkDirty();
        Debug.Log("[MiniProject] SaveLoadManager created!");
    }

    [MenuItem("LabC9/Mini Project - Save Load/Tạo Save Load UI")]
    static void SetupUI()
    {
        Canvas canvas = LabSetupHelper.GetOrCreateCanvas();
        Transform p = canvas.transform;

        LabSetupHelper.CreateText(p, "TitleText", "=== MINI PROJECT: Save/Load ===", new Vector2(0, 250), new Vector2(450, 50));

        // Player input
        var nameGo = LabSetupHelper.CreateInputField(p, "PlayerNameInput", "Tên player...", new Vector2(0, 200), new Vector2(300, 40));

        // Current info
        var infoGo = LabSetupHelper.CreateText(p, "CurrentInfoText", "Current game state...", new Vector2(0, 110), new Vector2(400, 140));

        // Action buttons
        var addScoreGo = LabSetupHelper.CreateButton(p, "AddScoreButton", "+100 Score", new Vector2(-120, 20), new Vector2(150, 35));
        var nextLvGo = LabSetupHelper.CreateButton(p, "NextLevelButton", "Next Level", new Vector2(40, 20), new Vector2(150, 35));

        // Save buttons
        LabSetupHelper.CreateText(p, "SaveLabel", "--- SAVE ---", new Vector2(-160, -20), new Vector2(120, 25));
        var s1 = LabSetupHelper.CreateButton(p, "SaveSlot1", "Save 1", new Vector2(-160, -50), new Vector2(120, 35));
        var s2 = LabSetupHelper.CreateButton(p, "SaveSlot2", "Save 2", new Vector2(-160, -90), new Vector2(120, 35));
        var s3 = LabSetupHelper.CreateButton(p, "SaveSlot3", "Save 3", new Vector2(-160, -130), new Vector2(120, 35));

        // Load buttons
        LabSetupHelper.CreateText(p, "LoadLabel", "--- LOAD ---", new Vector2(-30, -20), new Vector2(120, 25));
        var l1 = LabSetupHelper.CreateButton(p, "LoadSlot1", "Load 1", new Vector2(-30, -50), new Vector2(120, 35));
        var l2 = LabSetupHelper.CreateButton(p, "LoadSlot2", "Load 2", new Vector2(-30, -90), new Vector2(120, 35));
        var l3 = LabSetupHelper.CreateButton(p, "LoadSlot3", "Load 3", new Vector2(-30, -130), new Vector2(120, 35));

        // Slot info texts
        var si1 = LabSetupHelper.CreateText(p, "Slot1InfoText", "Slot 1: Empty", new Vector2(140, -50), new Vector2(200, 35));
        var si2 = LabSetupHelper.CreateText(p, "Slot2InfoText", "Slot 2: Empty", new Vector2(140, -90), new Vector2(200, 35));
        var si3 = LabSetupHelper.CreateText(p, "Slot3InfoText", "Slot 3: Empty", new Vector2(140, -130), new Vector2(200, 35));

        // Bottom buttons
        var newGameGo = LabSetupHelper.CreateButton(p, "NewGameButton", "New Game", new Vector2(-100, -180), new Vector2(150, 40));
        var deleteGo = LabSetupHelper.CreateButton(p, "DeleteAllButton", "Delete All", new Vector2(60, -180), new Vector2(150, 40));

        // Status
        var statusGo = LabSetupHelper.CreateText(p, "StatusText", "Ready!", new Vector2(0, -230), new Vector2(450, 50));

        // Wire up SaveLoadUI
        SaveLoadUI ui = canvas.gameObject.GetComponent<SaveLoadUI>();
        if (ui == null) ui = canvas.gameObject.AddComponent<SaveLoadUI>();

        ui.playerNameInput = nameGo.GetComponent<InputField>();
        ui.currentInfoText = infoGo.GetComponent<Text>();
        ui.saveSlot1Button = s1.GetComponent<Button>();
        ui.saveSlot2Button = s2.GetComponent<Button>();
        ui.saveSlot3Button = s3.GetComponent<Button>();
        ui.loadSlot1Button = l1.GetComponent<Button>();
        ui.loadSlot2Button = l2.GetComponent<Button>();
        ui.loadSlot3Button = l3.GetComponent<Button>();
        ui.slot1InfoText = si1.GetComponent<Text>();
        ui.slot2InfoText = si2.GetComponent<Text>();
        ui.slot3InfoText = si3.GetComponent<Text>();
        ui.addScoreButton = addScoreGo.GetComponent<Button>();
        ui.nextLevelButton = nextLvGo.GetComponent<Button>();
        ui.newGameButton = newGameGo.GetComponent<Button>();
        ui.deleteAllButton = deleteGo.GetComponent<Button>();
        ui.statusText = statusGo.GetComponent<Text>();

        LabSetupHelper.MarkDirty();
        Debug.Log("[MiniProject] Save Load UI setup done!");
    }

    [MenuItem("LabC9/Mini Project - Save Load/Tạo Full Setup (Manager + UI)")]
    static void FullSetup()
    {
        CreateManager();
        SetupUI();
        Debug.Log("[MiniProject] Full setup complete!");
    }
}
