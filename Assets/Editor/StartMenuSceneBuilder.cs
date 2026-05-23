using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class StartMenuSceneBuilder
{
    private const string StartMenuScenePath = "Assets/Scenes/StartMenu.unity";
    private const string GameScenePath = "Assets/Scenes/SampleScene.unity";

    [MenuItem("Semester323/Create Start Menu Scene")]
    public static void CreateStartMenuScene()
    {
        Directory.CreateDirectory("Assets/Scenes");

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "StartMenu";

        Camera camera = CreateCamera();
        CreateEventSystem();
        CreateCanvas(camera);

        EditorSceneManager.SaveScene(scene, StartMenuScenePath);
        AddScenesToBuildSettings();

        Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(StartMenuScenePath);
        Debug.Log("Start menu scene created at " + StartMenuScenePath);
    }

    private static Camera CreateCamera()
    {
        GameObject cameraObject = new GameObject("Main Camera");
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.08f, 0.11f, 0.12f);
        camera.orthographic = true;
        cameraObject.tag = "MainCamera";
        return camera;
    }

    private static void CreateEventSystem()
    {
        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<StandaloneInputModule>();
    }

    private static void CreateCanvas(Camera camera)
    {
        GameObject canvasObject = new GameObject("Start Menu Canvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = camera;
        canvas.planeDistance = 1f;
        canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObject.AddComponent<GraphicRaycaster>();

        StartMenuController controller = canvasObject.AddComponent<StartMenuController>();

        RectTransform root = canvas.GetComponent<RectTransform>();
        Image background = CreatePanel("Background", root, new Color(0.09f, 0.13f, 0.14f, 1f));
        Stretch(background.rectTransform);

        Image accent = CreatePanel("Accent Band", root, new Color(0.28f, 0.55f, 0.48f, 0.95f));
        RectTransform accentRect = accent.rectTransform;
        accentRect.anchorMin = new Vector2(0f, 0.72f);
        accentRect.anchorMax = new Vector2(1f, 1f);
        accentRect.offsetMin = Vector2.zero;
        accentRect.offsetMax = Vector2.zero;

        GameObject content = new GameObject("Menu Content");
        content.transform.SetParent(root, false);
        RectTransform contentRect = content.AddComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0.5f, 0.5f);
        contentRect.anchorMax = new Vector2(0.5f, 0.5f);
        contentRect.sizeDelta = new Vector2(520f, 420f);
        contentRect.anchoredPosition = Vector2.zero;

        VerticalLayoutGroup layout = content.AddComponent<VerticalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.spacing = 18f;
        layout.padding = new RectOffset(24, 24, 20, 20);
        layout.childControlWidth = true;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        Text title = CreateText("Title", contentRect, "Semester323", 54, FontStyle.Bold, Color.white);
        title.alignment = TextAnchor.MiddleCenter;
        title.GetComponent<LayoutElement>().preferredHeight = 90f;

        Text subtitle = CreateText("Subtitle", contentRect, "Begin your village story", 24, FontStyle.Normal, new Color(0.82f, 0.9f, 0.86f));
        subtitle.alignment = TextAnchor.MiddleCenter;
        subtitle.GetComponent<LayoutElement>().preferredHeight = 48f;

        Button startButton = CreateButton("Start Button", contentRect, "Start Game");
        startButton.onClick.AddListener(controller.StartGame);

        Button quitButton = CreateButton("Quit Button", contentRect, "Quit");
        quitButton.onClick.AddListener(controller.QuitGame);
    }

    private static Image CreatePanel(string name, Transform parent, Color color)
    {
        GameObject panelObject = new GameObject(name);
        panelObject.transform.SetParent(parent, false);
        Image image = panelObject.AddComponent<Image>();
        image.color = color;
        return image;
    }

    private static Text CreateText(string name, Transform parent, string value, int size, FontStyle style, Color color)
    {
        GameObject textObject = new GameObject(name);
        textObject.transform.SetParent(parent, false);
        Text text = textObject.AddComponent<Text>();
        text.text = value;
        text.font = GetDefaultFont();
        text.fontSize = size;
        text.fontStyle = style;
        text.color = color;
        textObject.AddComponent<LayoutElement>();
        return text;
    }

    private static Button CreateButton(string name, Transform parent, string label)
    {
        Image image = CreatePanel(name, parent, new Color(0.95f, 0.92f, 0.78f, 1f));
        RectTransform rect = image.rectTransform;
        rect.sizeDelta = new Vector2(320f, 64f);

        Button button = image.gameObject.AddComponent<Button>();
        ColorBlock colors = button.colors;
        colors.normalColor = new Color(0.95f, 0.92f, 0.78f, 1f);
        colors.highlightedColor = new Color(1f, 0.98f, 0.84f, 1f);
        colors.pressedColor = new Color(0.74f, 0.86f, 0.72f, 1f);
        colors.selectedColor = colors.highlightedColor;
        button.colors = colors;

        LayoutElement layout = image.gameObject.AddComponent<LayoutElement>();
        layout.preferredWidth = 320f;
        layout.preferredHeight = 64f;

        Text text = CreateText("Label", rect, label, 28, FontStyle.Bold, new Color(0.08f, 0.13f, 0.12f));
        text.alignment = TextAnchor.MiddleCenter;
        Stretch(text.rectTransform);

        return button;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void AddScenesToBuildSettings()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(StartMenuScenePath, true),
            new EditorBuildSettingsScene(GameScenePath, true)
        };
    }

    private static Font GetDefaultFont()
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        return font != null ? font : Resources.GetBuiltinResource<Font>("Arial.ttf");
    }
}
