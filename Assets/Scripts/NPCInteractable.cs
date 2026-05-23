using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Collider2D))]
public class NPCInteractable : MonoBehaviour
{
    [Header("NPC")]
    [SerializeField] private NPC npc;

    [Header("Interaction")]
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    [SerializeField] private float interactionRange = 1.5f;
    [SerializeField] private Vector2 interactionOffset = Vector2.zero;
    [SerializeField] private string interactionPrompt = "talk";

    private static GameObject promptCanvas;
    private static Text promptText;
    private bool playerInRange;
    private Transform player;

    private void Reset()
    {
        npc = GetComponent<NPC>();
        Collider2D trigger = GetComponent<Collider2D>();
        if (trigger != null)
            trigger.isTrigger = true;
    }

    private void OnValidate()
    {
        if (npc == null)
            npc = GetComponent<NPC>();

        Collider2D trigger = GetComponent<Collider2D>();
        if (trigger != null)
            trigger.isTrigger = true;
    }

    private void Update()
    {
        if (DialogueBoxUI.IsOpen)
        {
            HidePrompt();
            return;
        }

        RefreshPlayerRange();

        if (!playerInRange || !Input.GetKeyDown(interactKey))
            return;

        if (npc == null || !npc.HasDialogue)
            return;

        HidePrompt();
        DialogueBoxUI.Open(npc.DialogueData);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInRange = true;
        if (!DialogueBoxUI.IsOpen)
            ShowPrompt();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInRange = false;
        HidePrompt();
    }

    private void ShowPrompt()
    {
        if (npc != null && !npc.HasDialogue)
            return;

        EnsurePromptCanvas();
        promptText.text = "Press " + interactKey + " to " + interactionPrompt;
        promptCanvas.SetActive(true);
    }

    private void HidePrompt()
    {
        if (promptCanvas != null)
            promptCanvas.SetActive(false);
    }

    private void RefreshPlayerRange()
    {
        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
                player = playerObject.transform;
        }

        if (player == null)
            return;

        bool closeEnough = Vector2.Distance(GetInteractionCenter(), player.position) <= interactionRange;
        if (closeEnough == playerInRange)
            return;

        playerInRange = closeEnough;

        if (DialogueBoxUI.IsOpen)
            return;

        if (playerInRange)
            ShowPrompt();
        else
            HidePrompt();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.35f, 0.72f, 0.95f, 0.35f);
        Gizmos.DrawSphere(GetInteractionCenter(), interactionRange);
    }

    private Vector2 GetInteractionCenter()
    {
        return (Vector2)transform.position + interactionOffset;
    }

    private static void EnsurePromptCanvas()
    {
        if (promptCanvas != null)
            return;

        if (FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
        }

        promptCanvas = new GameObject("NPC Prompt Canvas");
        Canvas canvas = promptCanvas.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 900;
        promptCanvas.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        promptCanvas.AddComponent<GraphicRaycaster>();

        Image background = CreatePanel("Prompt Background", canvas.transform, new Color(0.05f, 0.08f, 0.12f, 0.88f));
        RectTransform backgroundRect = background.rectTransform;
        backgroundRect.anchorMin = new Vector2(0.5f, 0f);
        backgroundRect.anchorMax = new Vector2(0.5f, 0f);
        backgroundRect.sizeDelta = new Vector2(280f, 46f);
        backgroundRect.anchoredPosition = new Vector2(0f, 62f);

        promptText = CreateText("Prompt Text", backgroundRect, "", 20, FontStyle.Bold, new Color(0.88f, 0.94f, 1f));
        promptText.alignment = TextAnchor.MiddleCenter;
        Stretch(promptText.rectTransform);

        promptCanvas.SetActive(false);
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
        return text;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static Font GetDefaultFont()
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        return font != null ? font : Resources.GetBuiltinResource<Font>("Arial.ttf");
    }
}
