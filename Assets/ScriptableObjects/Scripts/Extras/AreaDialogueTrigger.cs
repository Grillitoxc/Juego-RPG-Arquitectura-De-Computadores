using UnityEngine;

public class AreaDialogueTrigger : MonoBehaviour
{
    public NPCDialogue areaDialogue;
    private bool alreadyTriggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (alreadyTriggered) return;
        if (other.CompareTag("Player"))
        {
            AreaDialogueManager.Instance.ShowDialogue(areaDialogue);
            alreadyTriggered = true;
        }
    }
}

