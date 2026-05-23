using UnityEngine;

[CreateAssetMenu(fileName = "DialogueNPC", menuName = "Scriptable Objects/DialogueNPC")]
public class DialogueNPC : ScriptableObject
{
    [Header("Speaker")]
    public string npcName;
    public Sprite npcPortrait;

    [Header("Lines")]
    [TextArea(2, 6)]
    public string[] dialogueLines;

    [Tooltip("Optional per-line flags. Match the length of Dialogue Lines, or leave empty.")]
    public bool[] autoProgressLines;

    [Header("Timing")]
    public float autoProgressDelay = 1.5f;
    public float typingSpeed = 0.05f;

    [Header("Voice")]
    public AudioClip voicesound;
    public float voicePitch = 1f;
}

