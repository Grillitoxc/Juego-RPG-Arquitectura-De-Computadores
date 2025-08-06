using UnityEngine;

public class MissionController : Singleton<MissionController>
{
    public GameObject portalToNextZone;
    public enum MissionStep { NotStarted, Started, TalkedToDrBit, RamsTaken, PC1Done, PC2Done, PC3Done, Completed }
    public MissionStep currentStep = MissionStep.NotStarted;

    private int completedPCs = 0;

    public void StartMission()
    {
        currentStep = MissionStep.Started;
        Debug.Log("Misión iniciada.");
    }

    public void OnDrBitTalked()
    {
        currentStep = MissionStep.TalkedToDrBit;
        Debug.Log("Has hablado con DrBit. Ahora puedes tomar las RAM.");
    }

    public void OnRamsTaken()
    {
        currentStep = MissionStep.RamsTaken;
        Debug.Log("Rams tomadas.");
    }

    public void CompletePC()
    {
        completedPCs++;
        Debug.Log("PC completado: " + completedPCs);

        if (completedPCs >= 3)
        {
            currentStep = MissionStep.Completed;
            Debug.Log("¡Misión completada!");
            OnMissionCompleted();
        }
    }

    private void OnMissionCompleted()
    {
        AreaDialogueManager.Instance.ShowDialogue(CreateMissionCompleteDialogue());
        // Habilitar el portal
        if (portalToNextZone != null)
            portalToNextZone.SetActive(true);
    }

    private NPCDialogue CreateMissionCompleteDialogue()
    {
        NPCDialogue dialogue = ScriptableObject.CreateInstance<NPCDialogue>();
        dialogue.Greeting = "¡Excelente trabajo! Configuraste correctamente todos los computadores del laboratorio.";
        dialogue.Lines = new DialogueLine[0];
        dialogue.Goodbye = "¡Misión cumplida! Ve a la puerta de la izquierda para ir a la siguiente sala del laboratorio.";
        return dialogue;
    }

    public bool CanInteractWithPCs()
    {
        return currentStep >= MissionStep.RamsTaken;
    }
}
