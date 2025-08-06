using UnityEngine;

public class CpuMissionController : Singleton<CpuMissionController>
{
    [SerializeField] private InstructionPanelUIManager uiManager;

    public enum CpuMissionState { NotStarted, Started, Playing, Completed }
    public CpuMissionState currentState = CpuMissionState.NotStarted;

    public void StartCpuMission()
    {
        if (currentState != CpuMissionState.NotStarted && currentState != CpuMissionState.Completed)
            return;

        currentState = CpuMissionState.Started;
        uiManager.StartInstructionMinigame(OnMissionCompleted);
    }

    private void OnMissionCompleted()
    {
        currentState = CpuMissionState.Completed;
        // Aquí puedes activar el portal, notificar al juego, etc.
        uiManager.ClosePanel();
    }
}
