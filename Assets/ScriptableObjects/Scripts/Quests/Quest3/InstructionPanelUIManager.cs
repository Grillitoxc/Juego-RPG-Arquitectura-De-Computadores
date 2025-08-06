using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;

public enum InstructionStage { Fetch, Decode, Execute }

public class InstructionPanelUIManager : MonoBehaviour
{
    [Header("Instruction Data")]
    [SerializeField] private InstructionData instructionData;

    [Header("Instruction Display")]
    [SerializeField] private TextMeshProUGUI instructionText;

    [Header("Buttons")]
    [SerializeField] private Button fetchButton;
    [SerializeField] private Button decodeButton;
    [SerializeField] private Button executeButton;

    [Header("CPI and Instruction Index Display")]
    [SerializeField] private TextMeshProUGUI cpiText;
    [SerializeField] private TextMeshProUGUI instructionIndexText;

    [Header("Dialogue Panel (feedback + diálogo)")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TextMeshProUGUI dialogueText;

    [Header("Panel Principal")]
    [SerializeField] private GameObject mainPanel;

    [Header("Player Control")]
    [SerializeField] private CharacterMovement playerController;

    private int currentInstructionIndex = 0;
    private int cyclesUsed = 0;
    private int errores = 0;
    private bool waitingForInput = false;

    private Action onMinigameCompleted;

    private void Update()
    {
        if (waitingForInput && Input.GetKeyDown(KeyCode.Space))
        {
            StopAllCoroutines();
            HideDialogue();
            ShowNextInstruction();
            waitingForInput = false;
        }
    }

    private void Awake()
    {
        fetchButton.onClick.AddListener(() => HandleStageSelected(InstructionStage.Fetch));
        decodeButton.onClick.AddListener(() => HandleStageSelected(InstructionStage.Decode));
        executeButton.onClick.AddListener(() => HandleStageSelected(InstructionStage.Execute));

        if (mainPanel != null)
            mainPanel.SetActive(false);
    }

    public void StartInstructionMinigame(Action onComplete = null)
    {
        if (mainPanel != null)
            mainPanel.SetActive(true);

        if (playerController != null)
            playerController.CanMove = false;

        currentInstructionIndex = 0;
        cyclesUsed = 0;
        errores = 0;
        onMinigameCompleted = onComplete;

        UpdateCPI();
        ShowDialogue("¡Comienza la misión! Lee cada instrucción y selecciona la etapa correcta: Fetch, Decode o Execute.", 2.5f);

        Invoke(nameof(ShowNextInstruction), 2.5f);
    }

    private void ShowNextInstruction()
    {
        if (currentInstructionIndex >= instructionData.instructions.Length)
        {
            FinishMinigame();
            return;
        }

        var instr = instructionData.instructions[currentInstructionIndex];
        ShowInstruction(instr.text, stage => OnStageSelected(stage));
        UpdateCPI();
    }

    private void ShowInstruction(string instruction, Action<InstructionStage> onSelect)
    {
        instructionText.text = instruction;
        instructionIndexText.text = $"Instrucción: {currentInstructionIndex + 1}/{instructionData.instructions.Length}";
        onStageSelected = onSelect;
        EnableOptionButtons(true);
        HideDialogue();
    }

    private Action<InstructionStage> onStageSelected;

    private void HandleStageSelected(InstructionStage selectedStage)
    {
        EnableOptionButtons(false);
        onStageSelected?.Invoke(selectedStage);
    }

    private void OnStageSelected(InstructionStage selected)
    {
        var instr = instructionData.instructions[currentInstructionIndex];
        bool correcto = (selected == instr.correctStage);

        if (correcto)
        {
            cyclesUsed += 1;
            ShowDialogue(instr.feedbackCorrecto, 4f);
        }
        else
        {
            cyclesUsed += 2;
            errores += 1;
            ShowDialogue(instr.feedbackIncorrecto, 4f);
        }

        currentInstructionIndex++;
        waitingForInput = true;
        StartCoroutine(WaitAndProceed(4f));
    }

    private IEnumerator WaitAndProceed(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (currentInstructionIndex >= instructionData.instructions.Length)
        {
            FinishMinigame();
        }
        else
        {
            HideDialogue();
            ShowNextInstruction();
            waitingForInput = false;
        }
    }

    private float GetCPI()
    {
        int count = Mathf.Max(1, currentInstructionIndex);
        return (float)cyclesUsed / count;
    }

    private void FinishMinigame()
    {
        float cpi = GetCPI();
        Debug.Log($"Misión completada. CPI final: {cpi:F2}, Errores: {errores}");

        StartCoroutine(FinalizeAfterDelay(4f));
    }

    private IEnumerator FinalizeAfterDelay(float delay)
    {
        ShowDialogue($"¡Misión completada!\nCPI final: {GetCPI():F2}\nErrores: {errores}");
        yield return new WaitForSeconds(delay);

        if (playerController != null)
            playerController.CanMove = true;

        ClosePanel();
        onMinigameCompleted?.Invoke();
    }

    public void ShowDialogue(string message, float autoHideDuration = 0f)
    {
        dialoguePanel.SetActive(true);
        dialogueText.text = message;
        if (autoHideDuration > 0f)
        {
            StopAllCoroutines();
            StartCoroutine(HideDialogueRoutine(autoHideDuration));
        }
    }

    private IEnumerator HideDialogueRoutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        HideDialogue();
    }

    public void HideDialogue()
    {
        dialoguePanel.SetActive(false);
    }

    public void UpdateCPI()
    {
        float cpi = GetCPI();
        cpiText.text = $"CPI: {cpi:F2}";
    }

    public void EnableOptionButtons(bool enable)
    {
        fetchButton.interactable = enable;
        decodeButton.interactable = enable;
        executeButton.interactable = enable;
    }

    public void ClosePanel()
    {
        if (mainPanel != null)
            mainPanel.SetActive(false);
    }
}
