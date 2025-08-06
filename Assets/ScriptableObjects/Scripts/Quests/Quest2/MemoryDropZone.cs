using UnityEngine;
using UnityEngine.EventSystems;

public class MemoryDropZone : MonoBehaviour, IDropHandler
{
    public MemoryType dropZoneType;

    public void OnDrop(PointerEventData eventData)
    {
        var card = eventData.pointerDrag.GetComponent<MemoryDataCard>();
        if (card != null)
        {
            if (card.correctMemoryType == dropZoneType)
            {
                card.SnapToDropZone(transform);
                // Ahora feedback completamente desde el SO:
                MemoryMinigameUIManager.Instance.ShowCardFeedback(card, true, dropZoneType);
                MemoryMinigameUIManager.Instance.CheckCompletion();
            }
            else
            {
                // Feedback contextual y con variantes de error
                MemoryMinigameUIManager.Instance.ShowCardFeedback(card, false, dropZoneType);
            }
        }
    }
}

