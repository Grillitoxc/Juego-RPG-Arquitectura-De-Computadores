using UnityEngine;

public class ProcessorPcInteraction : MonoBehaviour
{
    [Header("Configuración del PC sobre el procesador")]
    [SerializeField] private NPCDialogue minigameDialogue;
    [SerializeField] private GameObject interactionButton;

    private bool playerInZone = false;
    private bool minigameAlreadyStarted = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !minigameAlreadyStarted)
        {
            playerInZone = true;
            if (interactionButton != null)
                interactionButton.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInZone = false;
            if (interactionButton != null)
                interactionButton.SetActive(false);
        }
    }

    private void Update()
    {
        if (playerInZone && Input.GetKeyDown(KeyCode.E) && !minigameAlreadyStarted)
        {
            if (MemoryMissionController.Instance.CanStartMinigame())
            {
                AreaDialogueManager.Instance.ShowDialogue(minigameDialogue, StartMinigame);
                if (interactionButton != null)
                    interactionButton.SetActive(false);
            }
            else
            {
                AreaDialogueManager.Instance.ShowDialogue(
                    CreateFeedbackDialogue("Primero debes hablar con Dr. Bit para recibir las instrucciones de la misión.")
                );
            }
        }
    }

    private void StartMinigame()
    {
        minigameAlreadyStarted = true;
        MemoryMissionController.Instance.OnMinigameStarted();

        // Aquí invocarías la UI del minijuego de memoria:
        MemoryMinigameUIManager.Instance.OpenPanel();
        Debug.Log("Minijuego de jerarquía de memoria listo para mostrar.");
    }

    /// <summary>
    /// Crea un diálogo breve para feedback simple.
    /// </summary>
    private NPCDialogue CreateFeedbackDialogue(string feedback)
    {
        NPCDialogue dialogue = ScriptableObject.CreateInstance<NPCDialogue>();
        dialogue.Greeting = feedback;
        dialogue.Lines = new DialogueLine[0];
        dialogue.Goodbye = "Presiona espacio para continuar.";
        return dialogue;
    }
}
