using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : Singleton<DialogueManager>
{
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private Image npcIcon;
    [SerializeField] private TextMeshProUGUI npcNameTMP;
    [SerializeField] private TextMeshProUGUI dialogueTextTMP;

    public NPCInteraction NPCAvailable { get; set; }

    private Queue<string> dialogueQueue;
    private bool dialogueAnimated;
    private bool goodbyeShowed;

    // NEW: Animation control variables
    private Coroutine currentAnimation;
    private string currentText = "";
    [SerializeField] private CharacterMovement playerController;

    

    private void Start()
    {
        dialogueQueue = new Queue<string>();
    }

    private void Update()
    {
        if (NPCAvailable == null)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            ConfigureDialoguePanel(NPCAvailable.Dialogue);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            // If goodbye has been shown and animation finished, close the panel
            if (goodbyeShowed && dialogueAnimated)
            {
                OpenCloseDialoguePanel(false);
                goodbyeShowed = false;
                return;
            }

            // If animation is in progress, skip it and show the full text
            if (!dialogueAnimated)
            {
                SkipAnimation();
                return;
            }

            // If animation is finished, continue with the next dialogue line
            if (dialogueAnimated)
            {
                ContinueDialogue();
            }
        }
    }

    public void OpenCloseDialoguePanel(bool state)
    {
        dialoguePanel.SetActive(state);

        if (playerController != null)
        {
            playerController.CanMove = !state;
        }

        // Al cerrar, si es diálogo único, marca que ya fue realizado
        if (!state && NPCAvailable != null)
        {
            if (NPCAvailable.moveAfterDialogue)
            {
                var wpMove = NPCAvailable.GetComponent<WaypointMovement>();
                if (wpMove != null)
                    wpMove.EnableMovement();
            }

            if (NPCAvailable.uniqueDialogue)
            {
                NPCAvailable.MarkDialogueCompleted();
            }
        }
    }



    public void ConfigureDialoguePanel(NPCDialogue npcDialogue)
    {
        OpenCloseDialoguePanel(true);
        LoadDialogues(npcDialogue);
        npcIcon.sprite = npcDialogue.Icon;
        npcNameTMP.text = npcDialogue.Name;
        ShowAnimatedText(npcDialogue.Greeting);
    }

    private void LoadDialogues(NPCDialogue npcDialogue)
    {
        if (npcDialogue.Lines == null || npcDialogue.Lines.Length <= 0)
        {
            return;
        }

        for (int i = 0; i < npcDialogue.Lines.Length; i++)
        {
            dialogueQueue.Enqueue(npcDialogue.Lines[i].Text);
        }
    }

    private void ContinueDialogue()
    {
        if (NPCAvailable == null)
        {
            return;
        }

        if (goodbyeShowed)
        {
            return;
        }

        if (dialogueQueue.Count == 0)
        {
            string goodbye = NPCAvailable.Dialogue.Goodbye;
            ShowAnimatedText(goodbye);
            goodbyeShowed = true;
            return;
        }

        string nextDialogue = dialogueQueue.Dequeue();
        ShowAnimatedText(nextDialogue);
    }

    // NEW: Skip the typing animation and show the entire text instantly
    private void SkipAnimation()
    {
        if (currentAnimation != null)
        {
            StopCoroutine(currentAnimation);
        }
        dialogueTextTMP.text = currentText;
        dialogueAnimated = true;
        currentAnimation = null;
    }

    // Updated: Now tracks the current animation and text
    private void ShowAnimatedText(string dialogue)
    {
        if (currentAnimation != null)
        {
            StopCoroutine(currentAnimation);
        }
        currentText = dialogue;
        currentAnimation = StartCoroutine(AnimateDialogue(dialogue));
    }

    private IEnumerator AnimateDialogue(string dialogue)
    {
        dialogueAnimated = false;
        dialogueTextTMP.text = "";
        char[] characters = dialogue.ToCharArray();
        for (int i = 0; i < characters.Length; i++)
        {
            dialogueTextTMP.text += characters[i];
            yield return new WaitForSeconds(0.03f);
        }
        dialogueAnimated = true;
        currentAnimation = null;
    }
}
