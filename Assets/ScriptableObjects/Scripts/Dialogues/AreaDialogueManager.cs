using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AreaDialogueManager : Singleton<AreaDialogueManager>
{
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TextMeshProUGUI dialogueTextTMP;
    [SerializeField] private CharacterMovement playerController;

    private Queue<string> dialogueQueue;
    private bool dialogueAnimated;
    private bool goodbyeShowed;
    private Coroutine currentAnimation;
    private string currentText = "";

    private NPCDialogue currentDialogueSO;

    private System.Action onDialogueCompletedAction;

    private void Start()
    {
        dialogueQueue = new Queue<string>();
    }

    private void Update()
    {
        if (!dialoguePanel.activeSelf) return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (goodbyeShowed && dialogueAnimated)
            {
                OpenCloseDialoguePanel(false);
                goodbyeShowed = false;
                // Llama la acción si existe
                if (onDialogueCompletedAction != null)
                {
                    onDialogueCompletedAction.Invoke();
                    onDialogueCompletedAction = null;
                }
                return;
            }

            if (!dialogueAnimated)
            {
                SkipAnimation();
                return;
            }

            if (dialogueAnimated)
            {
                ContinueDialogue();
            }
        }
    }

    // NUEVO: versión sobrecargada que acepta un callback
    public void ShowDialogue(NPCDialogue dialogueSO, System.Action onCompleted = null)
    {
        currentDialogueSO = dialogueSO;
        onDialogueCompletedAction = onCompleted;
        OpenCloseDialoguePanel(true);
        LoadDialogues(dialogueSO);
        ShowAnimatedText(dialogueSO.Greeting);
    }

    private void LoadDialogues(NPCDialogue dialogueSO)
    {
        dialogueQueue.Clear();
        if (dialogueSO.Lines != null && dialogueSO.Lines.Length > 0)
        {
            foreach (var line in dialogueSO.Lines)
                dialogueQueue.Enqueue(line.Text);
        }
    }

    private void ContinueDialogue()
    {
        if (goodbyeShowed) return;

        if (dialogueQueue.Count == 0)
        {
            // Muestra el Goodbye real si existe
            if (currentDialogueSO != null && !string.IsNullOrEmpty(currentDialogueSO.Goodbye))
                ShowAnimatedText(currentDialogueSO.Goodbye);
            else
                ShowAnimatedText(""); // Por si acaso no hay Goodbye

            goodbyeShowed = true;
            return;
        }

        string nextDialogue = dialogueQueue.Dequeue();
        ShowAnimatedText(nextDialogue);
    }

    private void SkipAnimation()
    {
        if (currentAnimation != null)
            StopCoroutine(currentAnimation);

        dialogueTextTMP.text = currentText;
        dialogueAnimated = true;
        currentAnimation = null;
    }

    private void ShowAnimatedText(string dialogue)
    {
        if (currentAnimation != null)
            StopCoroutine(currentAnimation);

        currentText = dialogue;
        currentAnimation = StartCoroutine(AnimateDialogue(dialogue));
    }

    private IEnumerator AnimateDialogue(string dialogue)
    {
        dialogueAnimated = false;
        dialogueTextTMP.text = "";
        char[] chars = dialogue.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            dialogueTextTMP.text += chars[i];
            yield return new WaitForSeconds(0.03f);
        }
        dialogueAnimated = true;
        currentAnimation = null;
    }

    public void OpenCloseDialoguePanel(bool state)
    {
        dialoguePanel.SetActive(state);
        if (playerController != null)
            playerController.CanMove = !state;
    }
}
