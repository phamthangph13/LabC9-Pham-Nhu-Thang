using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

/// <summary>
/// Lab 6 - FileSaveSystem fields:
///   filePathText, fileContentText, statusText (Text)
///   playerNameInput, scoreInput (InputField)
///   saveButton, loadButton, deleteButton, showPathButton (Button)
/// </summary>
public class Lab6_Setup
{
    [MenuItem("LabC9/Lab 6 - File System/Tạo File Save UI")]
    static void Setup()
    {
        Canvas canvas = LabSetupHelper.GetOrCreateCanvas();
        Transform p = canvas.transform;

        LabSetupHelper.CreateText(p, "TitleText", "=== LAB 6: File System ===", new Vector2(0, 230), new Vector2(400, 50));

        var nameInputGo = LabSetupHelper.CreateInputField(p, "PlayerNameInput", "Tên player...", new Vector2(-100, 170), new Vector2(200, 40));
        var scoreInputGo = LabSetupHelper.CreateInputField(p, "ScoreInput", "Score...", new Vector2(120, 170), new Vector2(140, 40));

        var saveGo = LabSetupHelper.CreateButton(p, "SaveButton", "Save", new Vector2(-120, 110), new Vector2(140, 40));
        var loadGo = LabSetupHelper.CreateButton(p, "LoadButton", "Load", new Vector2(0, 110), new Vector2(140, 40));
        var deleteGo = LabSetupHelper.CreateButton(p, "DeleteButton", "Delete", new Vector2(120, 110), new Vector2(140, 40));
        var showPathGo = LabSetupHelper.CreateButton(p, "ShowPathButton", "Show Path", new Vector2(0, 60), new Vector2(200, 40));

        var filePathGo = LabSetupHelper.CreateText(p, "FilePathText", "Path info...", new Vector2(0, -20), new Vector2(450, 100));
        var fileContentGo = LabSetupHelper.CreateText(p, "FileContentText", "File content...", new Vector2(0, -130), new Vector2(450, 120));
        var statusGo = LabSetupHelper.CreateText(p, "StatusText", "Ready!", new Vector2(0, -220), new Vector2(450, 50));

        FileSaveSystem fss = canvas.gameObject.GetComponent<FileSaveSystem>();
        if (fss == null) fss = canvas.gameObject.AddComponent<FileSaveSystem>();

        fss.filePathText = filePathGo.GetComponent<Text>();
        fss.fileContentText = fileContentGo.GetComponent<Text>();
        fss.statusText = statusGo.GetComponent<Text>();
        fss.playerNameInput = nameInputGo.GetComponent<InputField>();
        fss.scoreInput = scoreInputGo.GetComponent<InputField>();
        fss.saveButton = saveGo.GetComponent<Button>();
        fss.loadButton = loadGo.GetComponent<Button>();
        fss.deleteButton = deleteGo.GetComponent<Button>();
        fss.showPathButton = showPathGo.GetComponent<Button>();

        LabSetupHelper.MarkDirty();
        Debug.Log("[Lab6] File Save UI setup done!");
    }
}
