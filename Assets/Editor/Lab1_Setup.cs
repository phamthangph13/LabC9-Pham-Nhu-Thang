using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class LabSetupHelper
{
    public static Canvas GetOrCreateCanvas()
    {
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas != null) return canvas;

        GameObject go = new GameObject("Canvas");
        canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        go.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        go.AddComponent<GraphicRaycaster>();

        // EventSystem
        if (Object.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<UnityEngine.EventSystems.EventSystem>();
            es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }
        return canvas;
    }

    public static GameObject CreateText(Transform parent, string name, string text, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var t = go.AddComponent<Text>();
        t.text = text;
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = 20;
        t.color = Color.white;
        t.alignment = TextAnchor.MiddleCenter;
        var rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return go;
    }

    public static GameObject CreateInputField(Transform parent, string name, string placeholder, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.color = new Color(0.2f, 0.2f, 0.2f, 1f);
        var rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        // Text child
        GameObject textGo = new GameObject("Text");
        textGo.transform.SetParent(go.transform, false);
        var textComp = textGo.AddComponent<Text>();
        textComp.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        textComp.fontSize = 18;
        textComp.color = Color.white;
        textComp.supportRichText = false;
        var trt = textGo.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
        trt.offsetMin = new Vector2(10, 0); trt.offsetMax = new Vector2(-10, 0);

        // Placeholder
        GameObject phGo = new GameObject("Placeholder");
        phGo.transform.SetParent(go.transform, false);
        var phText = phGo.AddComponent<Text>();
        phText.text = placeholder;
        phText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        phText.fontSize = 18;
        phText.fontStyle = FontStyle.Italic;
        phText.color = new Color(1, 1, 1, 0.3f);
        var phrt = phGo.GetComponent<RectTransform>();
        phrt.anchorMin = Vector2.zero; phrt.anchorMax = Vector2.one;
        phrt.offsetMin = new Vector2(10, 0); phrt.offsetMax = new Vector2(-10, 0);

        var input = go.AddComponent<InputField>();
        input.textComponent = textComp;
        input.placeholder = phText;
        return go;
    }

    public static GameObject CreateButton(Transform parent, string name, string label, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var img = go.AddComponent<Image>();
        img.color = new Color(0.2f, 0.6f, 0.9f, 1f);
        var rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        go.AddComponent<Button>();

        GameObject textGo = new GameObject("Text");
        textGo.transform.SetParent(go.transform, false);
        var t = textGo.AddComponent<Text>();
        t.text = label;
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = 18;
        t.color = Color.white;
        t.alignment = TextAnchor.MiddleCenter;
        var trt = textGo.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
        trt.offsetMin = Vector2.zero; trt.offsetMax = Vector2.zero;

        return go;
    }

    public static GameObject CreateSlider(Transform parent, string name, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        // Background
        GameObject bg = new GameObject("Background");
        bg.transform.SetParent(go.transform, false);
        var bgImg = bg.AddComponent<Image>();
        bgImg.color = new Color(0.3f, 0.3f, 0.3f, 1);
        var bgRt = bg.GetComponent<RectTransform>();
        bgRt.anchorMin = new Vector2(0, 0.25f); bgRt.anchorMax = new Vector2(1, 0.75f);
        bgRt.offsetMin = Vector2.zero; bgRt.offsetMax = Vector2.zero;

        // Fill Area
        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(go.transform, false);
        var fillAreaRt = fillArea.GetComponent<RectTransform>();
        fillAreaRt.anchorMin = new Vector2(0, 0.25f); fillAreaRt.anchorMax = new Vector2(1, 0.75f);
        fillAreaRt.offsetMin = Vector2.zero; fillAreaRt.offsetMax = Vector2.zero;

        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);
        var fillImg = fill.AddComponent<Image>();
        fillImg.color = new Color(0.2f, 0.6f, 0.9f, 1);
        var fillRt = fill.GetComponent<RectTransform>();
        fillRt.anchorMin = Vector2.zero; fillRt.anchorMax = Vector2.one;
        fillRt.offsetMin = Vector2.zero; fillRt.offsetMax = Vector2.zero;

        // Handle
        GameObject handleArea = new GameObject("Handle Slide Area");
        handleArea.transform.SetParent(go.transform, false);
        var handleAreaRt = handleArea.GetComponent<RectTransform>();
        handleAreaRt.anchorMin = Vector2.zero; handleAreaRt.anchorMax = Vector2.one;
        handleAreaRt.offsetMin = Vector2.zero; handleAreaRt.offsetMax = Vector2.zero;

        GameObject handle = new GameObject("Handle");
        handle.transform.SetParent(handleArea.transform, false);
        var handleImg = handle.AddComponent<Image>();
        handleImg.color = Color.white;
        var handleRt = handle.GetComponent<RectTransform>();
        handleRt.sizeDelta = new Vector2(20, 0);

        var slider = go.AddComponent<Slider>();
        slider.fillRect = fillRt;
        slider.handleRect = handleRt;
        slider.targetGraphic = handleImg;

        return go;
    }

    public static void MarkDirty()
    {
        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());
    }
}

/// <summary>
/// Lab 1 - MenuScene fields: nameInput (InputField), levelSlider (Slider), levelText (Text), playButton (Button)
/// Lab 1 - GameScene fields: playerNameText (Text), levelText (Text), scoreText (Text), addScoreButton (Button), backButton (Button)
/// </summary>
public class Lab1_Setup
{
    [MenuItem("LabC9/Lab 1 - Passing Data/Tạo Menu Scene")]
    static void SetupMenuScene()
    {
        Canvas canvas = LabSetupHelper.GetOrCreateCanvas();
        Transform p = canvas.transform;

        LabSetupHelper.CreateText(p, "TitleText", "=== LAB 1: MENU ===", new Vector2(0, 200), new Vector2(400, 50));

        var nameGo = LabSetupHelper.CreateInputField(p, "NameInput", "Nhập tên...", new Vector2(0, 100), new Vector2(300, 40));
        var sliderGo = LabSetupHelper.CreateSlider(p, "LevelSlider", new Vector2(0, 30), new Vector2(300, 30));
        var levelTextGo = LabSetupHelper.CreateText(p, "LevelText", "Level: 1", new Vector2(0, 60), new Vector2(200, 30));
        var playGo = LabSetupHelper.CreateButton(p, "PlayButton", "PLAY", new Vector2(0, -50), new Vector2(200, 50));

        // Add & wire MenuScene
        MenuScene ms = canvas.gameObject.GetComponent<MenuScene>();
        if (ms == null) ms = canvas.gameObject.AddComponent<MenuScene>();

        ms.nameInput = nameGo.GetComponent<InputField>();
        ms.levelSlider = sliderGo.GetComponent<Slider>();
        ms.levelText = levelTextGo.GetComponent<Text>();
        ms.playButton = playGo.GetComponent<Button>();

        LabSetupHelper.MarkDirty();
        Debug.Log("[Lab1] Menu Scene setup done!");
    }

    [MenuItem("LabC9/Lab 1 - Passing Data/Tạo Game Scene")]
    static void SetupGameScene()
    {
        Canvas canvas = LabSetupHelper.GetOrCreateCanvas();
        Transform p = canvas.transform;

        LabSetupHelper.CreateText(p, "TitleText", "=== LAB 1: GAME ===", new Vector2(0, 200), new Vector2(400, 50));

        var playerNameGo = LabSetupHelper.CreateText(p, "PlayerNameText", "Player: ???", new Vector2(0, 120), new Vector2(400, 40));
        var levelGo = LabSetupHelper.CreateText(p, "LevelText", "Level: ?", new Vector2(0, 80), new Vector2(400, 40));
        var scoreGo = LabSetupHelper.CreateText(p, "ScoreText", "Score: 0", new Vector2(0, 40), new Vector2(400, 40));
        var addScoreGo = LabSetupHelper.CreateButton(p, "AddScoreButton", "+10 Score", new Vector2(0, -30), new Vector2(200, 50));
        var backGo = LabSetupHelper.CreateButton(p, "BackButton", "Back to Menu", new Vector2(0, -100), new Vector2(200, 50));

        GameScene gs = canvas.gameObject.GetComponent<GameScene>();
        if (gs == null) gs = canvas.gameObject.AddComponent<GameScene>();

        gs.playerNameText = playerNameGo.GetComponent<Text>();
        gs.levelText = levelGo.GetComponent<Text>();
        gs.scoreText = scoreGo.GetComponent<Text>();
        gs.addScoreButton = addScoreGo.GetComponent<Button>();
        gs.backButton = backGo.GetComponent<Button>();

        LabSetupHelper.MarkDirty();
        Debug.Log("[Lab1] Game Scene setup done!");
    }
}
