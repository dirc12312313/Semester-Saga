using UnityEngine;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    [SerializeField] private GameObject menuOverlay;
    [SerializeField] private Transform tabsRoot;
    [SerializeField] private TabController tabController;
    [SerializeField] private GameObject pauseMenuPage;
    [SerializeField] private int pauseMenuTabIndex = 2;

    private bool isOpen;
    private float previousTimeScale = 1f;

    private void Awake()
    {
        FixCanvasScale();
        CacheReferences();
        EnsureTabsInsideOverlay();
        ConfigureMenuLayout();
    }

    private void Start()
    {
        if (tabController != null)
            tabController.TabSelected += OnTabSelected;

        BuildPauseMenuButtons();
        CloseMenu();
    }

    private void OnDestroy()
    {
        if (tabController != null)
            tabController.TabSelected -= OnTabSelected;
    }

    private void Update()
    {
        if (DialogueBoxUI.IsOpen)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isOpen)
                ResumeGame();
            else
                OpenMenu(pauseMenuTabIndex);
        }
    }

    private void OnTabSelected(int tabIndex)
    {
        if (isOpen)
            return;

        OpenMenu(tabIndex);
    }

    public void OpenMenu(int tabIndex)
    {
        if (menuOverlay != null)
            menuOverlay.SetActive(true);

        if (!isOpen)
        {
            previousTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            isOpen = true;
        }

        if (tabIndex == pauseMenuTabIndex)
            BuildPauseMenuButtons();

        if (tabController != null)
            tabController.ActivateTab(tabIndex, true);
        else if (pauseMenuPage != null)
            pauseMenuPage.SetActive(tabIndex == pauseMenuTabIndex);
    }

    public void ResumeGame()
    {
        CloseMenu();
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void CloseMenu()
    {
        isOpen = false;
        Time.timeScale = previousTimeScale;

        if (tabController != null)
        {
            foreach (GameObject page in tabController.pages)
            {
                if (page != null)
                    page.SetActive(false);
            }
        }

        if (menuOverlay != null)
            menuOverlay.SetActive(false);
    }

    private void CacheReferences()
    {
        if (menuOverlay == null)
        {
            Transform menuTransform = transform.Find("Menu");
            if (menuTransform != null)
                menuOverlay = menuTransform.gameObject;
        }

        if (tabsRoot == null)
        {
            Transform tabs = transform.Find("Menu/Tabs");
            if (tabs == null)
                tabs = transform.Find("Tabs");
            tabsRoot = tabs;
        }

        if (tabController == null)
            tabController = GetComponentInChildren<TabController>(true);

        if (pauseMenuPage == null && tabController != null &&
            pauseMenuTabIndex >= 0 && pauseMenuTabIndex < tabController.pages.Length)
        {
            pauseMenuPage = tabController.pages[pauseMenuTabIndex];
        }
    }

    private void EnsureTabsInsideOverlay()
    {
        if (tabsRoot == null || menuOverlay == null)
            return;

        if (tabsRoot.parent == menuOverlay.transform)
            return;

        tabsRoot.SetParent(menuOverlay.transform, false);
        tabsRoot.SetAsLastSibling();
    }

    private void ConfigureMenuLayout()
    {
        if (menuOverlay == null)
            return;

        Transform pages = menuOverlay.transform.Find("Pages");
        if (pages is RectTransform pagesRect)
            StretchFullScreen(pagesRect);

        if (pauseMenuPage == null)
            return;

        RectTransform menuPageRect = pauseMenuPage.GetComponent<RectTransform>();
        if (menuPageRect != null)
            StretchFullScreen(menuPageRect);

        Image panelImage = pauseMenuPage.GetComponent<Image>();
        if (panelImage != null)
        {
            panelImage.sprite = null;
            panelImage.color = new Color(0.08f, 0.1f, 0.12f, 0.88f);
        }
    }

    private void FixCanvasScale()
    {
        RectTransform rect = GetComponent<RectTransform>();
        if (rect != null && rect.localScale.sqrMagnitude < 0.01f)
            rect.localScale = Vector3.one;
    }

    private void BuildPauseMenuButtons()
    {
        if (pauseMenuPage == null)
            return;

        ConfigureMenuLayout();

        Transform existing = pauseMenuPage.transform.Find("PauseMenuButtons");
        if (existing != null)
            Destroy(existing.gameObject);

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (font == null)
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");

        GameObject buttonRoot = new GameObject("PauseMenuButtons");
        buttonRoot.transform.SetParent(pauseMenuPage.transform, false);
        buttonRoot.transform.SetAsLastSibling();

        RectTransform rootRect = buttonRoot.AddComponent<RectTransform>();
        StretchFullScreen(rootRect);

        VerticalLayoutGroup layout = buttonRoot.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(0, 0, 80, 80);
        layout.spacing = 28f;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        CreateMenuLabel(buttonRoot.transform, "Paused", font, 42);
        CreateMenuButton(buttonRoot.transform, "Resume Game", font, ResumeGame);
        CreateMenuButton(buttonRoot.transform, "Quit Game", font, QuitGame);
    }

    private static void CreateMenuLabel(Transform parent, string label, Font font, int size)
    {
        GameObject labelObject = new GameObject(label);
        labelObject.transform.SetParent(parent, false);

        Text text = labelObject.AddComponent<Text>();
        text.text = label;
        text.font = font;
        text.fontSize = size;
        text.fontStyle = FontStyle.Bold;
        text.color = new Color(0.95f, 0.9f, 0.7f);
        text.alignment = TextAnchor.MiddleCenter;

        LayoutElement layout = labelObject.AddComponent<LayoutElement>();
        layout.preferredHeight = 56f;
        layout.preferredWidth = 480f;
    }

    private void CreateMenuButton(Transform parent, string label, Font font, UnityEngine.Events.UnityAction onClick)
    {
        GameObject buttonObject = new GameObject(label + " Button");
        buttonObject.transform.SetParent(parent, false);

        Image image = buttonObject.AddComponent<Image>();
        image.color = new Color(0.22f, 0.32f, 0.28f, 1f);

        Button button = buttonObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(onClick);

        LayoutElement layout = buttonObject.AddComponent<LayoutElement>();
        layout.preferredHeight = 72f;
        layout.preferredWidth = 420f;
        layout.minWidth = 420f;

        GameObject textObject = new GameObject("Label");
        textObject.transform.SetParent(buttonObject.transform, false);

        Text text = textObject.AddComponent<Text>();
        text.text = label;
        text.font = font;
        text.fontSize = 30;
        text.fontStyle = FontStyle.Bold;
        text.color = new Color(0.98f, 0.96f, 0.88f);
        text.alignment = TextAnchor.MiddleCenter;

        RectTransform textRect = textObject.GetComponent<RectTransform>();
        StretchFullScreen(textRect);
    }

    private static void StretchFullScreen(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = Vector2.zero;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
