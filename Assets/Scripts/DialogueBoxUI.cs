using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DialogueBoxUI : MonoBehaviour
{
    private static DialogueBoxUI instance;

    private GameObject root;
    private Text nameText;
    private Text dialogueText;
    private Text continueHintText;
    private Image portraitImage;
    private AudioSource voiceSource;

    private DialogueNPC currentData;
    private int lineIndex;
    private bool isOpen;
    private bool isTyping;
    private bool advanceRequested;
    private bool skipTyping;
    private float previousTimeScale = 1f;
    private Coroutine dialogueRoutine;

    public static bool IsOpen => instance != null && instance.isOpen;

    public static void Open(DialogueNPC data)
    {
        if (data == null || data.dialogueLines == null || data.dialogueLines.Length == 0)
            return;

        EnsureInstance();
        instance.BeginDialogue(data);
    }

    private static void EnsureInstance()
    {
        if (instance != null)
            return;

        GameObject interfaceObject = new GameObject("Dialogue Box UI");
        instance = interfaceObject.AddComponent<DialogueBoxUI>();
        instance.voiceSource = interfaceObject.AddComponent<AudioSource>();
        instance.voiceSource.playOnAwake = false;
        instance.BuildInterface();
    }

    private void Update()
    {
        if (!isOpen)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Close();
            return;
        }

        if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            Advance();
    }

    private void BeginDialogue(DialogueNPC data)
    {
        if (dialogueRoutine != null)
            StopCoroutine(dialogueRoutine);

        currentData = data;
        lineIndex = 0;
        advanceRequested = false;
        skipTyping = false;
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        isOpen = true;

        nameText.text = string.IsNullOrWhiteSpace(data.npcName) ? "???" : data.npcName;

        if (portraitImage != null)
        {
            portraitImage.sprite = data.npcPortrait;
            portraitImage.enabled = data.npcPortrait != null;
        }

        root.SetActive(true);
        dialogueRoutine = StartCoroutine(RunDialogue());
    }

    private IEnumerator RunDialogue()
    {
        while (lineIndex < currentData.dialogueLines.Length)
        {
            yield return TypeLine(currentData.dialogueLines[lineIndex]);

            if (ShouldAutoProgress(lineIndex))
            {
                float delay = Mathf.Max(0.1f, currentData.autoProgressDelay);
                yield return new WaitForSecondsRealtime(delay);
            }
            else
            {
                SetContinueHint();
                advanceRequested = false;

                while (!advanceRequested)
                    yield return null;
            }

            lineIndex++;
        }

        Close();
    }

    private IEnumerator TypeLine(string line)
    {
        isTyping = true;
        skipTyping = false;
        dialogueText.text = string.Empty;
        continueHintText.text = string.Empty;

        string safeLine = string.IsNullOrEmpty(line) ? "..." : line;
        float delay = Mathf.Max(0.01f, currentData.typingSpeed);

        for (int i = 0; i < safeLine.Length; i++)
        {
            if (skipTyping)
            {
                dialogueText.text = safeLine;
                break;
            }

            dialogueText.text += safeLine[i];

            if (currentData.voicesound != null && i % 2 == 0)
                PlayVoiceBlip();

            yield return new WaitForSecondsRealtime(delay);
        }

        isTyping = false;
        skipTyping = false;
    }

    private void Advance()
    {
        if (!isOpen)
            return;

        if (isTyping)
        {
            skipTyping = true;
            return;
        }

        advanceRequested = true;
    }

    private void SetContinueHint()
    {
        continueHintText.text = lineIndex < currentData.dialogueLines.Length - 1
            ? "Press E / Space to continue"
            : "Press E / Space to close";
    }

    private bool ShouldAutoProgress(int index)
    {
        if (currentData.autoProgressLines == null || index >= currentData.autoProgressLines.Length)
            return false;

        return currentData.autoProgressLines[index];
    }

    private void PlayVoiceBlip()
    {
        voiceSource.pitch = currentData.voicePitch;
        voiceSource.PlayOneShot(currentData.voicesound);
    }

    public void Close()
    {
        if (dialogueRoutine != null)
        {
            StopCoroutine(dialogueRoutine);
            dialogueRoutine = null;
        }

        Time.timeScale = previousTimeScale;
        isOpen = false;
        isTyping = false;
        advanceRequested = false;
        skipTyping = false;
        currentData = null;

        if (root != null)
            root.SetActive(false);
    }

    private void BuildInterface()
    {
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        root = new GameObject("Dialogue Canvas");
        root.transform.SetParent(transform, false);

        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1100;
        root.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        root.AddComponent<GraphicRaycaster>();

        RectTransform canvasRect = canvas.GetComponent<RectTransform>();

        Image box = CreatePanel("Dialogue Box", canvasRect, Color.white);
        RectTransform boxRect = box.rectTransform;
        boxRect.anchorMin = new Vector2(0.5f, 0f);
        boxRect.anchorMax = new Vector2(0.5f, 0f);
        boxRect.pivot = new Vector2(0.5f, 0f);
        boxRect.sizeDelta = new Vector2(920f, 190f);
        boxRect.anchoredPosition = new Vector2(0f, 36f);

        Sprite boxSprite = LoadDialogueBoxSprite();
        if (boxSprite != null)
        {
            box.sprite = boxSprite;
            box.type = Image.Type.Sliced;
            box.color = Color.white;
        }
        else
        {
            box.color = new Color(0.08f, 0.10f, 0.14f, 0.94f);
        }

        HorizontalLayoutGroup layout = box.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.padding = new RectOffset(24, 24, 20, 20);
        layout.spacing = 20f;
        layout.childAlignment = TextAnchor.MiddleLeft;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = true;

        portraitImage = CreatePanel("Portrait", boxRect, new Color(0.15f, 0.18f, 0.22f, 1f));
        LayoutElement portraitLayout = portraitImage.gameObject.AddComponent<LayoutElement>();
        portraitLayout.preferredWidth = 120f;
        portraitLayout.preferredHeight = 120f;
        portraitImage.preserveAspect = true;

        GameObject textColumn = new GameObject("Text Column");
        textColumn.transform.SetParent(boxRect, false);
        VerticalLayoutGroup textLayout = textColumn.AddComponent<VerticalLayoutGroup>();
        textLayout.spacing = 10f;
        textLayout.childAlignment = TextAnchor.UpperLeft;
        textLayout.childControlWidth = true;
        textLayout.childControlHeight = true;
        textLayout.childForceExpandWidth = true;
        textLayout.childForceExpandHeight = false;

        LayoutElement textColumnLayout = textColumn.AddComponent<LayoutElement>();
        textColumnLayout.flexibleWidth = 1f;

        nameText = CreateText("NPC Name", textColumn.transform, "", 26, FontStyle.Bold, Color.black);
        nameText.alignment = TextAnchor.MiddleLeft;
        nameText.GetComponent<LayoutElement>().preferredHeight = 34f;

        dialogueText = CreateText("Dialogue Text", textColumn.transform, "", 22, FontStyle.Normal, Color.black);
        dialogueText.alignment = TextAnchor.UpperLeft;
        dialogueText.horizontalOverflow = HorizontalWrapMode.Wrap;
        dialogueText.verticalOverflow = VerticalWrapMode.Overflow;
        LayoutElement dialogueLayout = dialogueText.GetComponent<LayoutElement>();
        dialogueLayout.preferredHeight = 72f;
        dialogueLayout.flexibleHeight = 1f;

        continueHintText = CreateText("Continue Hint", textColumn.transform, "", 16, FontStyle.Italic, new Color(0.2f, 0.2f, 0.2f, 1f));
        continueHintText.alignment = TextAnchor.MiddleRight;
        continueHintText.GetComponent<LayoutElement>().preferredHeight = 24f;

        root.SetActive(false);
    }

    private static Sprite LoadDialogueBoxSprite()
    {
        Sprite sprite = Resources.Load<Sprite>("DialogueBoxSimple");
        if (sprite != null)
            return sprite;

        Sprite[] sprites = Resources.LoadAll<Sprite>("DialogueBoxSimple");
        return sprites != null && sprites.Length > 0 ? sprites[0] : null;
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

    private static Font GetDefaultFont()
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        return font != null ? font : Resources.GetBuiltinResource<Font>("Arial.ttf");
    }
}
