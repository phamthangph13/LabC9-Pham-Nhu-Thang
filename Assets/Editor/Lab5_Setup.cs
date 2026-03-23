using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

/// <summary>
/// Lab 5 - GameConfig: ScriptableObject with defaultPlayerName, startingLives, maxLives, moveSpeed, etc.
/// Lab 5 - ConfigDisplay fields:
///   gameConfig (GameConfig), configInfoText, levelInfoText (Text),
///   difficultySlider (Slider), difficultyText (Text)
/// </summary>
public class Lab5_Setup
{
    [MenuItem("LabC9/Lab 5 - ScriptableObject/Tạo GameConfig Asset")]
    static void CreateConfigAsset()
    {
        GameConfig asset = ScriptableObject.CreateInstance<GameConfig>();
        // Use the actual field names from GameConfig.cs
        asset.defaultPlayerName = "Hero";
        asset.startingLives = 3;
        asset.maxLives = 5;
        asset.moveSpeed = 5f;
        asset.jumpForce = 10f;
        asset.maxLevel = 10;
        asset.difficultyMultiplier = 1f;

        string path = "Assets/Lab5_ScriptableObject/GameConfig.asset";
        AssetDatabase.CreateAsset(asset, path);
        AssetDatabase.SaveAssets();
        EditorUtility.FocusProjectWindow();
        Selection.activeObject = asset;
        Debug.Log("[Lab5] GameConfig asset created at: " + path);
    }

    [MenuItem("LabC9/Lab 5 - ScriptableObject/Tạo Config Display UI")]
    static void SetupUI()
    {
        Canvas canvas = LabSetupHelper.GetOrCreateCanvas();
        Transform p = canvas.transform;

        LabSetupHelper.CreateText(p, "TitleText", "=== LAB 5: ScriptableObject ===", new Vector2(0, 230), new Vector2(450, 50));

        var configInfoGo = LabSetupHelper.CreateText(p, "ConfigInfoText", "Config info...", new Vector2(-160, 40), new Vector2(280, 300));
        var levelInfoGo = LabSetupHelper.CreateText(p, "LevelInfoText", "Level info...", new Vector2(160, 40), new Vector2(280, 300));
        var sliderGo = LabSetupHelper.CreateSlider(p, "DifficultySlider", new Vector2(0, -150), new Vector2(300, 30));
        var diffTextGo = LabSetupHelper.CreateText(p, "DifficultyText", "Difficulty: 1.0x", new Vector2(0, -120), new Vector2(200, 30));

        ConfigDisplay cd = canvas.gameObject.GetComponent<ConfigDisplay>();
        if (cd == null) cd = canvas.gameObject.AddComponent<ConfigDisplay>();

        cd.configInfoText = configInfoGo.GetComponent<Text>();
        cd.levelInfoText = levelInfoGo.GetComponent<Text>();
        cd.difficultySlider = sliderGo.GetComponent<Slider>();
        cd.difficultyText = diffTextGo.GetComponent<Text>();

        // Try to auto-assign the GameConfig asset
        string[] guids = AssetDatabase.FindAssets("t:GameConfig");
        if (guids.Length > 0)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guids[0]);
            cd.gameConfig = AssetDatabase.LoadAssetAtPath<GameConfig>(assetPath);
            Debug.Log("[Lab5] Auto-assigned GameConfig from: " + assetPath);
        }
        else
        {
            Debug.LogWarning("[Lab5] No GameConfig asset found! Create it first via menu.");
        }

        LabSetupHelper.MarkDirty();
        Debug.Log("[Lab5] Config Display UI setup done!");
    }
}
