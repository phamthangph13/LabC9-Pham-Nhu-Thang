using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

/// <summary>
/// Lab 4 - JsonDemo fields:
///   jsonOutputText, dataInfoText, statusText (Text)
///   nameInput (InputField)
///   serializeButton, deserializeButton, prettyPrintButton, complexButton (Button)
/// </summary>
public class Lab4_Setup
{
    [MenuItem("LabC9/Lab 4 - JSON Serialization/Tạo JSON Demo UI")]
    static void Setup()
    {
        Canvas canvas = LabSetupHelper.GetOrCreateCanvas();
        Transform p = canvas.transform;

        LabSetupHelper.CreateText(p, "TitleText", "=== LAB 4: JSON Serialization ===", new Vector2(0, 230), new Vector2(450, 50));

        var nameInputGo = LabSetupHelper.CreateInputField(p, "NameInput", "Nhập tên...", new Vector2(0, 170), new Vector2(300, 40));
        var dataInfoGo = LabSetupHelper.CreateText(p, "DataInfoText", "Data info here...", new Vector2(-160, 50), new Vector2(280, 200));
        var jsonOutputGo = LabSetupHelper.CreateText(p, "JsonOutputText", "JSON output here...", new Vector2(160, 50), new Vector2(280, 200));

        var serGo = LabSetupHelper.CreateButton(p, "SerializeButton", "Serialize", new Vector2(-120, -80), new Vector2(150, 40));
        var desGo = LabSetupHelper.CreateButton(p, "DeserializeButton", "Deserialize", new Vector2(60, -80), new Vector2(150, 40));
        var prettyGo = LabSetupHelper.CreateButton(p, "PrettyPrintButton", "Pretty Print", new Vector2(-120, -130), new Vector2(150, 40));
        var complexGo = LabSetupHelper.CreateButton(p, "ComplexButton", "Complex Data", new Vector2(60, -130), new Vector2(150, 40));

        var statusGo = LabSetupHelper.CreateText(p, "StatusText", "Ready!", new Vector2(0, -190), new Vector2(450, 60));

        JsonDemo demo = canvas.gameObject.GetComponent<JsonDemo>();
        if (demo == null) demo = canvas.gameObject.AddComponent<JsonDemo>();

        demo.jsonOutputText = jsonOutputGo.GetComponent<Text>();
        demo.dataInfoText = dataInfoGo.GetComponent<Text>();
        demo.statusText = statusGo.GetComponent<Text>();
        demo.nameInput = nameInputGo.GetComponent<InputField>();
        demo.serializeButton = serGo.GetComponent<Button>();
        demo.deserializeButton = desGo.GetComponent<Button>();
        demo.prettyPrintButton = prettyGo.GetComponent<Button>();
        demo.complexButton = complexGo.GetComponent<Button>();

        LabSetupHelper.MarkDirty();
        Debug.Log("[Lab4] JSON Demo UI setup done!");
    }
}
