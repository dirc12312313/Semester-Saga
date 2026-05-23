using UnityEngine;

/// <summary>
/// Attach to an NPC GameObject. Assign a DialogueNPC asset in the Inspector.
/// Pair with NPCInteractable so the player can start the conversation.
/// </summary>
public class NPC : MonoBehaviour
{
    [SerializeField] private DialogueNPC dialogueData;

    public DialogueNPC DialogueData => dialogueData;

    public bool HasDialogue =>
        dialogueData != null &&
        dialogueData.dialogueLines != null &&
        dialogueData.dialogueLines.Length > 0;
}
