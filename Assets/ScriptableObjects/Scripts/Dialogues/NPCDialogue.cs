using UnityEngine;
using System;

[CreateAssetMenu(menuName = "NPC Dialogue")]
public class NPCDialogue : ScriptableObject
{
    [Header("Info")]
    public string Name;
    public Sprite Icon;

    [Header("Greetings")]
    [TextArea] public string Greeting;

    [Header("DialogueLines")]
    public DialogueLine[] Lines;

    [Header("Goodbyes")]
    [TextArea] public string Goodbye;
}

[Serializable]
public class DialogueLine
{
    [TextArea] public string Text;
}
