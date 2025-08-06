using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MinigameDialoguePanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI dialogueTextTMP;
    [SerializeField] private GameObject panel;

    private Queue<string> lines;
    private System.Action onDialogueEnd;

    public void ShowDialogue(string[] dialogueLines, System.Action onFinished = null)
    {
        panel.SetActive(true);
        lines = new Queue<string>(dialogueLines);
        onDialogueEnd = onFinished;
        NextLine();
    }

    void Update()
    {
        if (!panel.activeSelf) return;
    }

    private void NextLine()
    {
        if (lines.Count == 0)
        {
            panel.SetActive(false);
            onDialogueEnd?.Invoke();
            return;
        }
        dialogueTextTMP.text = lines.Dequeue();
    }

    public void Hide()
    {
        panel.SetActive(false);
    }
}
