using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BookReviewInterface : MonoBehaviour
{
    private static BookReviewInterface instance;

    private GameObject root;
    private Text titleText;
    private Text bodyText;
    private float previousTimeScale = 1f;
    private bool isOpen;

    public static void Open(BookInteractable book)
    {
        EnsureInstance();
        instance.Show(book);
    }

    private static void EnsureInstance()
    {
        if (instance != null)
            return;

        GameObject interfaceObject = new GameObject("Book Review Interface");
        instance = interfaceObject.AddComponent<BookReviewInterface>();
        instance.BuildInterface();
    }

    private void Update()
    {
        if (isOpen && Input.GetKeyDown(KeyCode.Escape))
            Close();
    }

    private void Show(BookInteractable book)
    {
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        isOpen = true;

        titleText.text = book.BookTitle;
        bodyText.text = BuildBody(book);
        root.SetActive(true);
    }

    public void Close()
    {
        Time.timeScale = previousTimeScale;
        isOpen = false;
        root.SetActive(false);
    }

    private string BuildBody(BookInteractable book)
    {
        StringBuilder builder = new StringBuilder();
        builder.AppendLine(book.ReviewText);

        if (book.ReviewPoints != null && book.ReviewPoints.Length > 0)
        {
            builder.AppendLine();
            builder.AppendLine("Review Points");

            foreach (string point in book.ReviewPoints)
            {
                if (!string.IsNullOrWhiteSpace(point))
                    builder.AppendLine("- " + point);
            }
        }

        return builder.ToString();
    }

    private void BuildInterface()
    {
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        root = new GameObject("Book Review Canvas");
        root.transform.SetParent(transform, false);

        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1200;
        root.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        root.AddComponent<GraphicRaycaster>();

        RectTransform canvasRect = canvas.GetComponent<RectTransform>();

        Image overlay = CreatePanel("Overlay", canvasRect, new Color(0.02f, 0.03f, 0.03f, 0.82f));
        Stretch(overlay.rectTransform);

        Image page = CreatePanel("Review Page", canvasRect, new Color(0.92f, 0.86f, 0.68f, 1f));
        RectTransform pageRect = page.rectTransform;
        pageRect.anchorMin = new Vector2(0.5f, 0.5f);
        pageRect.anchorMax = new Vector2(0.5f, 0.5f);
        pageRect.sizeDelta = new Vector2(620f, 520f);
        pageRect.anchoredPosition = Vector2.zero;

        VerticalLayoutGroup pageLayout = page.gameObject.AddComponent<VerticalLayoutGroup>();
        pageLayout.padding = new RectOffset(40, 40, 32, 28);
        pageLayout.spacing = 18f;
        pageLayout.childAlignment = TextAnchor.UpperCenter;
        pageLayout.childControlWidth = true;
        pageLayout.childForceExpandWidth = true;
        pageLayout.childForceExpandHeight = false;

        titleText = CreateText("Book Title", pageRect, "", 34, FontStyle.Bold, new Color(0.12f, 0.10f, 0.07f));
        titleText.alignment = TextAnchor.MiddleCenter;
        titleText.GetComponent<LayoutElement>().preferredHeight = 52f;

        Image divider = CreatePanel("Divider", pageRect, new Color(0.42f, 0.31f, 0.18f, 0.7f));
        LayoutElement dividerLayout = divider.gameObject.AddComponent<LayoutElement>();
        dividerLayout.preferredHeight = 2f;

        ScrollRect scrollRect = CreateScrollArea(pageRect);
        bodyText = CreateText("Review Text", scrollRect.content, "", 20, FontStyle.Normal, new Color(0.15f, 0.12f, 0.08f));
        bodyText.alignment = TextAnchor.UpperLeft;
        bodyText.horizontalOverflow = HorizontalWrapMode.Wrap;
        bodyText.verticalOverflow = VerticalWrapMode.Overflow;

        ContentSizeFitter fitter = bodyText.gameObject.AddComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        StretchWidth(bodyText.rectTransform);

        Button closeButton = CreateButton("Close Button", pageRect, "Close");
        closeButton.onClick.AddListener(Close);

        root.SetActive(false);
    }

    private ScrollRect CreateScrollArea(Transform parent)
    {
        Image viewportImage = CreatePanel("Text Viewport", parent, new Color(0.98f, 0.93f, 0.76f, 0.45f));
        LayoutElement viewportLayout = viewportImage.gameObject.AddComponent<LayoutElement>();
        viewportLayout.preferredHeight = 300f;
        viewportLayout.flexibleHeight = 1f;

        Mask mask = viewportImage.gameObject.AddComponent<Mask>();
        mask.showMaskGraphic = true;

        GameObject content = new GameObject("Content");
        content.transform.SetParent(viewportImage.rectTransform, false);
        RectTransform contentRect = content.AddComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0f, 1f);
        contentRect.anchorMax = new Vector2(1f, 1f);
        contentRect.pivot = new Vector2(0.5f, 1f);
        contentRect.offsetMin = new Vector2(18f, 0f);
        contentRect.offsetMax = new Vector2(-18f, 0f);

        VerticalLayoutGroup contentLayout = content.AddComponent<VerticalLayoutGroup>();
        contentLayout.childControlWidth = true;
        contentLayout.childControlHeight = true;
        contentLayout.childForceExpandWidth = true;
        contentLayout.childForceExpandHeight = false;

        ContentSizeFitter contentFitter = content.AddComponent<ContentSizeFitter>();
        contentFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        ScrollRect scrollRect = viewportImage.gameObject.AddComponent<ScrollRect>();
        scrollRect.content = contentRect;
        scrollRect.viewport = viewportImage.rectTransform;
        scrollRect.horizontal = false;
        scrollRect.movementType = ScrollRect.MovementType.Clamped;

        return scrollRect;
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
        Image image = CreatePanel(name, parent, new Color(0.18f, 0.27f, 0.24f, 1f));
        Button button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;

        LayoutElement layout = image.gameObject.AddComponent<LayoutElement>();
        layout.preferredWidth = 220f;
        layout.preferredHeight = 52f;

        Text text = CreateText("Label", image.rectTransform, label, 22, FontStyle.Bold, new Color(0.96f, 0.92f, 0.78f));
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

    private static void StretchWidth(RectTransform rect)
    {
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static Font GetDefaultFont()
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        return font != null ? font : Resources.GetBuiltinResource<Font>("Arial.ttf");
    }
}
