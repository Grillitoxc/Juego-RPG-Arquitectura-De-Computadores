using UnityEngine;

public class RamsTableInteraction : MonoBehaviour
{
    [SerializeField] private GameObject ramsTable;      // Mesa con RAMs
    [SerializeField] private GameObject emptyTable;     // Mesa vacía
    [SerializeField] private GameObject interactionButton;
    [SerializeField] private NPCDialogue dialogue;      // ScriptableObject con el diálogo

    private bool alreadyInteracted = false;
    private bool playerInZone = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsInteractionAvailable()) return;

        if (other.CompareTag("Player") && !alreadyInteracted)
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
        if (!IsInteractionAvailable()) return;

        if (playerInZone && !alreadyInteracted && Input.GetKeyDown(KeyCode.E))
        {
            AreaDialogueManager.Instance.ShowDialogue(dialogue, OnDialogueCompleted);

            if (interactionButton != null)
                interactionButton.SetActive(false);
        }
    }

    private bool IsInteractionAvailable()
    {
        return MissionController.Instance.currentStep >= MissionController.MissionStep.TalkedToDrBit;
    }

    public void OnDialogueCompleted()
    {
        alreadyInteracted = true;

        if (ramsTable != null) ramsTable.SetActive(false);
        if (emptyTable != null) emptyTable.SetActive(true);

        MissionController.Instance.OnRamsTaken();
    }
}
