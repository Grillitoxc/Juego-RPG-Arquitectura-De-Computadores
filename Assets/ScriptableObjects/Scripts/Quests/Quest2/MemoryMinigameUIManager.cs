using UnityEngine;

public class MemoryMinigameUIManager : Singleton<MemoryMinigameUIManager>
{
    [SerializeField] private GameObject minigamePanel; // Panel completo a activar/desactivar
    [SerializeField] private GameObject itemsPanel; // Panel de tarjetas
    [SerializeField] private GameObject dropZonesPanel; // Panel de zonas de memoria
    [SerializeField] private MinigameDialoguePanel dialoguePanel;
    [SerializeField] private MemoryFeedback feedbackDatabase;
    public GameObject nextZoneDestination; // El punto de destino al que se transporta el jugador
    public GameObject player;              // Referencia al jugador (puedes arrastrar el objeto Player aquí)

    public void OpenPanel()
    {
        minigamePanel.SetActive(true);
        ShowInitialInstructions();
    }

    public void ClosePanel()
    {
        minigamePanel.SetActive(false);
    }

    public void ShowCardFeedback(MemoryDataCard card, bool isCorrect, MemoryType dropZone)
    {
        if (feedbackDatabase == null)
        {
            ShowFeedback(isCorrect ? "¡Correcto!" : "Incorrecto. Intenta de nuevo.");
            return;
        }

        var entry = feedbackDatabase.GetFeedbackEntryByName(card.gameObject.name);
        if (entry == null)
        {
            ShowFeedback(isCorrect ? "¡Correcto!" : "Incorrecto. Intenta de nuevo.");
            return;
        }

        if (isCorrect)
        {
            ShowFeedback(entry.correctFeedback);
        }
        else
        {
            if (entry.wrongDrops != null)
            {
                foreach (var wrong in entry.wrongDrops)
                {
                    if (wrong.wrongMemoryType == dropZone)
                    {
                        if (wrong.feedbacks != null && wrong.feedbacks.Length > 0)
                        {
                            int idx = Random.Range(0, wrong.feedbacks.Length);
                            ShowFeedback(wrong.feedbacks[idx]);
                            return;
                        }
                    }
                }
            }
            ShowFeedback("Eso no es correcto. Piensa en el uso y la capacidad de la memoria.");
        }
    }

    public void ShowFeedback(string message)
    {
        dialoguePanel.ShowDialogue(new string[] { message });
    }

    private void ShowInitialInstructions()
    {
        ShowFeedback("Arrastra cada tarjeta a la memoria correspondiente. ¡Piensa bien tu decisión!");
    }

    public void CheckCompletion()
    {
        // Encuentra todas las tarjetas
        var cards = FindObjectsOfType<MemoryDataCard>();
        foreach (var card in cards)
        {
            // Si alguna no está como hijo de su dropzone correcta, aún no termina
            var dropZone = card.transform.parent.GetComponent<MemoryDropZone>();
            if (dropZone == null || dropZone.dropZoneType != card.correctMemoryType)
                return;
        }
        // Si todas las tarjetas están en su dropzone correcta, se completa el minijuego
        MemoryMissionController.Instance.OnMinigameCompleted(true);
        OnMinigameCompleted();

    }

    public void OnMinigameCompleted()
    {
        ShowFeedback("¡Muy bien! Has completado el desafío de la jerarquía de memoria.");
        Invoke(nameof(HandleTeleportAndClose), 4f);
    }

    private void HandleTeleportAndClose()
    {   
        FindObjectOfType<ScreenShakeController>().ShakeScreen();
        ClosePanel();
    }
}
