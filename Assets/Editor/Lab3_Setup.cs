using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

/// <summary>
/// Lab 3 - HighScoreManager fields:
///   currentScoreText, highScoreText, statusText (Text)
///   scoreInput (InputField)
///   addScoreButton, saveButton, loadButton, resetButton (Button)
/// </summary>
public class Lab3_Setup
{
    [MenuItem("LabC9/Lab 3 - PlayerPrefs/Tạo HighScore UI")]
    static void Setup()
    {
        Canvas canvas = LabSetupHelper.GetOrCreateCanvas();
        Transform p = canvas.transform;

        LabSetupHelper.CreateText(p, "TitleText", "=== LAB 3: PlayerPrefs ===", new Vector2(0, 220), new Vector2(400, 50));

        var currentScoreGo = LabSetupHelper.CreateText(p, "CurrentScoreText", "Current Score: 0", new Vector2(0, 160), new Vector2(300, 40));
        var highScoreGo = LabSetupHelper.CreateText(p, "HighScoreText", "High Score: 0", new Vector2(0, 120), new Vector2(300, 40));
        var scoreInputGo = LabSetupHelper.CreateInputField(p, "ScoreInput", "Nhập điểm...", new Vector2(0, 70), new Vector2(200, 40));

        var addGo = LabSetupHelper.CreateButton(p, "AddScoreButton", "Add Score", new Vector2(-80, 10), new Vector2(150, 40));
        var saveGo = LabSetupHelper.CreateButton(p, "SaveButton", "Save", new Vector2(80, 10), new Vector2(150, 40));
        var loadGo = LabSetupHelper.CreateButton(p, "LoadButton", "Load", new Vector2(-80, -40), new Vector2(150, 40));
        var resetGo = LabSetupHelper.CreateButton(p, "ResetButton", "Reset All", new Vector2(80, -40), new Vector2(150, 40));

        var statusGo = LabSetupHelper.CreateText(p, "StatusText", "Ready!", new Vector2(0, -110), new Vector2(450, 80));

        HighScoreManager mgr = canvas.gameObject.GetComponent<HighScoreManager>();
        if (mgr == null) mgr = canvas.gameObject.AddComponent<HighScoreManager>();

        mgr.currentScoreText = currentScoreGo.GetComponent<Text>();
        mgr.highScoreText = highScoreGo.GetComponent<Text>();
        mgr.statusText = statusGo.GetComponent<Text>();
        mgr.scoreInput = scoreInputGo.GetComponent<InputField>();
        mgr.addScoreButton = addGo.GetComponent<Button>();
        mgr.saveButton = saveGo.GetComponent<Button>();
        mgr.loadButton = loadGo.GetComponent<Button>();
        mgr.resetButton = resetGo.GetComponent<Button>();

        LabSetupHelper.MarkDirty();
        Debug.Log("[Lab3] HighScore UI setup done!");
    }
}
