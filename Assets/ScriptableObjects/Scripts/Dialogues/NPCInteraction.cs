using UnityEngine;

public class NPCInteraction : MonoBehaviour
{
    [Header("Avance de misión (opcional)")]
    [SerializeField] private bool mission1DialogueCompleted = false;
    [SerializeField] private bool mission2DialogueCompleted = false;

    [Header("Waypoint Movement")]
    public bool moveAfterDialogue = false;

    [Header("Opciones de Diálogo")]
    public bool uniqueDialogue = false;

    private bool dialogueCompleted = false;
    private WaypointMovement waypointMovement;

    [SerializeField] private GameObject npcButtonInteraction;
    [SerializeField] private NPCDialogue npcDialogue;
    public NPCDialogue Dialogue => npcDialogue;

    private void Awake()
    {
        waypointMovement = GetComponent<WaypointMovement>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && (!uniqueDialogue || !dialogueCompleted))
        {
            DialogueManager.Instance.NPCAvailable = this;

            if (npcButtonInteraction != null)
                npcButtonInteraction.SetActive(true);

            // Inicia automáticamente el diálogo si no es interactivo
            if (uniqueDialogue && npcDialogue != null)
            {
                DialogueManager.Instance.ConfigureDialoguePanel(npcDialogue);
            }
        }
    }


    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            DialogueManager.Instance.NPCAvailable = null;
            if (npcButtonInteraction != null)
                npcButtonInteraction.SetActive(false);
        }
    }

    public void MarkDialogueCompleted()
    {
        dialogueCompleted = true;

        if (npcButtonInteraction != null)
            npcButtonInteraction.SetActive(false);

        // Avanza misión si corresponde
        if (mission1DialogueCompleted)
        {
            MissionController.Instance.OnDrBitTalked();
        }

        if (mission2DialogueCompleted)
        {
            MemoryMissionController.Instance.OnDrBitTalked();
        }
    }
}
