using UnityEngine;

public class PCInteraction : MonoBehaviour
{
    [Header("Configuración del PC")]
    [SerializeField] private NPCDialogue pcDialogue;           
    [SerializeField] private GameObject interactionButton;     
    [SerializeField] private string correctRAM;                
    [SerializeField] private int pcIndex;                      

    private bool playerInZone = false;
    private bool alreadyCompleted = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !alreadyCompleted)
        {
            playerInZone = true;
            if (MissionController.Instance.CanInteractWithPCs())
            {
                if (interactionButton != null)
                    interactionButton.SetActive(true);
            }
            else
            {
                Debug.Log("Primero necesitas tomar las RAM de la mesa.");
            }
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
        if (playerInZone && Input.GetKeyDown(KeyCode.E) && !alreadyCompleted)
        {
            if (MissionController.Instance.CanInteractWithPCs())
            {
                AreaDialogueManager.Instance.ShowDialogue(pcDialogue, AskRAMChoice);
                if (interactionButton != null)
                    interactionButton.SetActive(false);
            }
            else
            {
                AreaDialogueManager.Instance.ShowDialogue(CreateFeedbackDialogue("Aún no tienes las RAM. Tómalas de la mesa primero."));
            }
        }
    }


    private void AskRAMChoice()
    {
        RAMSelectionUI.Instance.ShowOptions(OnRAMSelected);
    }

    private void OnRAMSelected(string selectedRAM)
    {
        bool correct = selectedRAM == correctRAM;
        string feedback = GetFeedback(selectedRAM, correct);

        RAMSelectionUI.Instance.HidePanel();

        if (correct)
        {
            alreadyCompleted = true;
            RAMSelectionUI.Instance.HideCorrectOption(correctRAM);
            AreaDialogueManager.Instance.ShowDialogue(CreateFeedbackDialogue(feedback));
            MissionController.Instance.CompletePC();
        }
        else
        {
            AreaDialogueManager.Instance.ShowDialogue(
                CreateFeedbackDialogue(feedback + " Vuelve a intentarlo."),
                AskRAMChoice
            );
        }
    }

    /// <summary>
    /// Devuelve feedback según PC y elección.
    /// </summary>
    private string GetFeedback(string selectedRAM, bool correct)
    {
        switch (pcIndex)
        {
            case 1: // PC Gráfica
                return correct ?
                    "¡Excelente! Para edición gráfica intensiva necesitas mucha capacidad, y elegiste perfecto." :
                    "Esta RAM no es óptima para edición gráfica. Necesitas más capacidad (GB).";

            case 2: // Servidor Ligero
                return correct ?
                    "¡Perfecto! El servidor ligero necesita equilibrio justo entre capacidad y velocidad." :
                    "La elección no es óptima para un servidor ligero. Necesitas un balance adecuado entre capacidad y velocidad.";

            case 3: // PC Gamer
                return correct ?
                    "¡Muy bien! La velocidad es clave en juegos competitivos, acertaste con esta RAM." :
                    "Esta RAM no tiene la velocidad suficiente para juegos competitivos. Busca más MHz.";

            default:
                return correct ?
                    "¡Muy buena elección!" :
                    "Esa no es la RAM adecuada para este equipo.";
        }
    }

    /// <summary>
    /// Crea el diálogo final de feedback.
    /// </summary>
    private NPCDialogue CreateFeedbackDialogue(string feedback)
    {
        NPCDialogue dialogue = ScriptableObject.CreateInstance<NPCDialogue>();
        dialogue.Greeting = feedback;
        dialogue.Lines = new DialogueLine[0];

        dialogue.Goodbye = alreadyCompleted ?
            "¡Listo! Ahora continúa con los otros computadores." :
            "Presiona espacio e intenta nuevamente.";

        return dialogue;
    }
}
