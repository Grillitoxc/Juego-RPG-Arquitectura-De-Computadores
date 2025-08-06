using UnityEngine;
using UnityEngine.EventSystems;

public class MemoryDataCard : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public MemoryType correctMemoryType;

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;

    public Vector2 originalAnchoredPosition;
    public Transform originalParent;
    private bool originalPositionSaved = false;
    public bool correctlyDropped = false; // <- Nuevo

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!originalPositionSaved)
        {
            originalAnchoredPosition = rectTransform.anchoredPosition;
            originalParent = transform.parent;
            originalPositionSaved = true;
        }

        canvasGroup.blocksRaycasts = false;

        // Trae la tarjeta al frente del canvas
        Canvas rootCanvas = GetComponentInParent<Canvas>();
        if (rootCanvas != null)
            transform.SetParent(rootCanvas.transform, true);

        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!correctlyDropped) // Solo si no ha sido ya acertada
            rectTransform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;

        // Si NO fue correctamente dropeada (parent sigue siendo canvas, no dropzone)
        if (!correctlyDropped)
        {
            transform.SetParent(originalParent, true);
            rectTransform.anchoredPosition = originalAnchoredPosition;
        }
    }

    // Llamado por DropZone al hacer drop válido
    public void SnapToDropZone(Transform dropZone)
    {
        correctlyDropped = true;
        transform.SetParent(dropZone, true);
        rectTransform.anchoredPosition = Vector2.zero;
        gameObject.SetActive(false); // Oculta la tarjeta al acertar
    }
}
