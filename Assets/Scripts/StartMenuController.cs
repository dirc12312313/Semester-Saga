using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartMenuController : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "SampleScene";
    [SerializeField] private float minimumLoadingSeconds = 2.4f;

    private static bool hasShownStartMenu;
    private GameObject menuPanel;
    private GameObject loadingPanel;
    private Image loadingFill;
    private Text loadingStatus;
    private Button startButton;
    private Button quitButton;
    private bool isLoading;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void ShowStartMenuOnGameSceneLoad()
    {
        if (hasShownStartMenu || SceneManager.GetActiveScene().name != "SampleScene")
            return;

        hasShownStartMenu = true;
        Time.timeScale = 0f;
        CreateRuntimeMenu();
    }

    public void StartGame()
    {
        if (isLoading)
            return;

        hasShownStartMenu = true;
        StartCoroutine(LoadThenStartGame());
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private IEnumerator LoadThenStartGame()
    {
        isLoading = true;
        SetButtonsInteractable(false);
        ShowLoadingScreen();

        float elapsed = 0f;
        AsyncOperation loadOperation = null;
        bool needsSceneLoad = SceneManager.GetActiveScene().name != gameSceneName;

        if (needsSceneLoad)
        {
            loadOperation = SceneManager.LoadSceneAsync(gameSceneName);
            loadOperation.allowSceneActivation = false;
        }

        while (elapsed < minimumLoadingSeconds || !IsSceneReady(loadOperation))
        {
            elapsed += Time.unscaledDeltaTime;
            float timeProgress = Mathf.Clamp01(elapsed / minimumLoadingSeconds);
            float sceneProgress = loadOperation == null ? 1f : Mathf.Clamp01(loadOperation.progress / 0.9f);
            float progress = Mathf.Min(timeProgress, sceneProgress);
            SetLoadingProgress(progress);
            yield return null;
        }

        SetLoadingProgress(1f);
        yield return new WaitForSecondsRealtime(0.2f);

        Time.timeScale = 1f;

        if (loadOperation != null)
        {
            loadOperation.allowSceneActivation = true;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private bool IsSceneReady(AsyncOperation loadOperation)
    {
        return loadOperation == null || loadOperation.progress >= 0.9f;
    }

    private void SetButtonsInteractable(bool interactable)
    {
        if (startButton != null)
            startButton.interactable = interactable;

        if (quitButton != null)
            quitButton.interactable = interactable;
    }

    private void ShowLoadingScreen()
    {
        if (menuPanel != null)
            menuPanel.SetActive(false);

        if (loadingPanel != null)
            loadingPanel.SetActive(true);

        SetLoadingProgress(0f);
    }

    private void SetLoadingProgress(float progress)
    {
        if (loadingFill != null)
            loadingFill.fillAmount = progress;

        if (loadingStatus != null)
            loadingStatus.text = "Loading " + Mathf.RoundToInt(progress * 100f) + "%";
    }

    private static void CreateRuntimeMenu()
    {
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        GameObject canvasObject = new GameObject("Start Menu Canvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;
        canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObject.AddComponent<GraphicRaycaster>();

        StartMenuController controller = canvasObject.AddComponent<StartMenuController>();
        RectTransform root = canvas.GetComponent<RectTransform>();
        controller.BuildMenu(root);
        controller.BuildLoadingScreen(root);
    }

    private void BuildMenu(RectTransform root)
    {
        Image background = CreatePanel("Night Village Backdrop", root, new Color(0.045f, 0.075f, 0.078f, 0.98f));
        Stretch(background.rectTransform);

        Image skyBand = CreatePanel("Dawn Sky Band", root, new Color(0.20f, 0.42f, 0.38f, 0.92f));
        SetAnchors(skyBand.rectTransform, new Vector2(0f, 0.68f), Vector2.one);

        Image groundBand = CreatePanel("Ground Shadow Band", root, new Color(0.11f, 0.16f, 0.12f, 0.95f));
        SetAnchors(groundBand.rectTransform, Vector2.zero, new Vector2(1f, 0.22f));

        menuPanel = new GameObject("Main Menu Panel");
        menuPanel.transform.SetParent(root, false);
        RectTransform menuRect = menuPanel.AddComponent<RectTransform>();
        menuRect.anchorMin = new Vector2(0.5f, 0.5f);
        menuRect.anchorMax = new Vector2(0.5f, 0.5f);
        menuRect.sizeDelta = new Vector2(620f, 500f);
        menuRect.anchoredPosition = new Vector2(0f, -12f);

        VerticalLayoutGroup layout = menuPanel.AddComponent<VerticalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        layout.spacing = 16f;
        layout.padding = new RectOffset(44, 44, 34, 30);

        Text eyebrow = CreateText("Eyebrow", menuRect, "A 2D STORY MODE", 18, FontStyle.Bold, new Color(0.70f, 0.88f, 0.79f));
        eyebrow.alignment = TextAnchor.MiddleCenter;
        eyebrow.GetComponent<LayoutElement>().preferredHeight = 34f;

        Text title = CreateText("Title", menuRect, "Semester Saga", 64, FontStyle.Bold, Color.white);
        title.alignment = TextAnchor.MiddleCenter;
        title.GetComponent<LayoutElement>().preferredHeight = 96f;
        title.gameObject.AddComponent<Shadow>().effectColor = new Color(0f, 0f, 0f, 0.45f);

        Text subtitle = CreateText("Subtitle", menuRect, "Take your Exam !!", 22, FontStyle.Normal, new Color(0.86f, 0.92f, 0.86f));
        subtitle.alignment = TextAnchor.MiddleCenter;
        subtitle.horizontalOverflow = HorizontalWrapMode.Wrap;
        subtitle.GetComponent<LayoutElement>().preferredHeight = 64f;

        CreateDivider(menuRect);

        startButton = CreateButton("Start Button", menuRect, "Start Game", new Color(0.94f, 0.86f, 0.55f), new Color(0.08f, 0.12f, 0.10f));
        startButton.onClick.AddListener(StartGame);

        quitButton = CreateButton("Quit Button", menuRect, "Quit", new Color(0.20f, 0.31f, 0.29f), new Color(0.92f, 0.96f, 0.91f));
        quitButton.onClick.AddListener(QuitGame);

        Text footer = CreateText("Footer", menuRect, "Use WASD or arrow keys after loading finishes.", 16, FontStyle.Normal, new Color(0.64f, 0.74f, 0.68f));
        footer.alignment = TextAnchor.MiddleCenter;
        footer.GetComponent<LayoutElement>().preferredHeight = 34f;
    }

    private void BuildLoadingScreen(RectTransform root)
    {
        loadingPanel = new GameObject("Loading Screen");
        loadingPanel.transform.SetParent(root, false);
        RectTransform loadingRect = loadingPanel.AddComponent<RectTransform>();
        Stretch(loadingRect);

        Image background = loadingPanel.AddComponent<Image>();
        background.color = new Color(0.035f, 0.055f, 0.06f, 0.99f);

        GameObject content = new GameObject("Loading Content");
        content.transform.SetParent(loadingRect, false);
        RectTransform contentRect = content.AddComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0.5f, 0.5f);
        contentRect.anchorMax = new Vector2(0.5f, 0.5f);
        contentRect.sizeDelta = new Vector2(520f, 220f);

        VerticalLayoutGroup layout = content.AddComponent<VerticalLayoutGroup>();
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;
        layout.spacing = 18f;

        Text title = CreateText("Loading Title", contentRect, "Preparing the village", 34, FontStyle.Bold, Color.white);
        title.alignment = TextAnchor.MiddleCenter;
        title.GetComponent<LayoutElement>().preferredHeight = 56f;

        Text hint = CreateText("Loading Hint", contentRect, "Setting the map, camera, and player in place.", 18, FontStyle.Normal, new Color(0.76f, 0.86f, 0.80f));
        hint.alignment = TextAnchor.MiddleCenter;
        hint.GetComponent<LayoutElement>().preferredHeight = 36f;

        Image barBackground = CreatePanel("Loading Bar", contentRect, new Color(0.16f, 0.23f, 0.22f, 1f));
        LayoutElement barLayout = barBackground.gameObject.AddComponent<LayoutElement>();
        barLayout.preferredWidth = 420f;
        barLayout.preferredHeight = 22f;

        loadingFill = CreatePanel("Loading Fill", barBackground.rectTransform, new Color(0.91f, 0.78f, 0.42f, 1f));
        loadingFill.type = Image.Type.Filled;
        loadingFill.fillMethod = Image.FillMethod.Horizontal;
        loadingFill.fillOrigin = 0;
        loadingFill.fillAmount = 0f;
        Stretch(loadingFill.rectTransform);

        loadingStatus = CreateText("Loading Status", contentRect, "Loading 0%", 18, FontStyle.Bold, new Color(0.91f, 0.95f, 0.90f));
        loadingStatus.alignment = TextAnchor.MiddleCenter;
        loadingStatus.GetComponent<LayoutElement>().preferredHeight = 32f;

        loadingPanel.SetActive(false);
    }

    private static void CreateDivider(Transform parent)
    {
        Image divider = CreatePanel("Divider", parent, new Color(0.63f, 0.78f, 0.68f, 0.55f));
        LayoutElement layout = divider.gameObject.AddComponent<LayoutElement>();
        layout.preferredWidth = 360f;
        layout.preferredHeight = 2f;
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

    private static Button CreateButton(string name, Transform parent, string label, Color normalColor, Color textColor)
    {
        Image image = CreatePanel(name, parent, normalColor);
        image.rectTransform.sizeDelta = new Vector2(320f, 60f);

        Button button = image.gameObject.AddComponent<Button>();
        ColorBlock colors = button.colors;
        colors.normalColor = normalColor;
        colors.highlightedColor = Color.Lerp(normalColor, Color.white, 0.18f);
        colors.pressedColor = Color.Lerp(normalColor, Color.black, 0.12f);
        colors.selectedColor = colors.highlightedColor;
        colors.disabledColor = new Color(normalColor.r, normalColor.g, normalColor.b, 0.45f);
        button.colors = colors;

        LayoutElement layout = image.gameObject.AddComponent<LayoutElement>();
        layout.preferredWidth = 320f;
        layout.preferredHeight = 60f;

        Text text = CreateText("Label", image.rectTransform, label, 26, FontStyle.Bold, textColor);
        text.alignment = TextAnchor.MiddleCenter;
        Stretch(text.rectTransform);

        return button;
    }

    private static void SetAnchors(RectTransform rect, Vector2 min, Vector2 max)
    {
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void Stretch(RectTransform rect)
    {
        SetAnchors(rect, Vector2.zero, Vector2.one);
    }

    private static Font GetDefaultFont()
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        return font != null ? font : Resources.GetBuiltinResource<Font>("Arial.ttf");
    }
}
