using UnityEngine;
using UnityEngine.EventSystems;

public class DragDrop : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    [SerializeField] private Canvas canvas;

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;

    private Vector2 originalPosition;
    private Transform originalParent;
    private bool droppedOnSlot = false;
    private bool isDragable = true;

    public enum ItemType
    {
        Esponja,
        Rociador,
        Medicina,
        Vendas
    }

    public ItemType itemType;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
    }

    void Start()
    {
        string KEY_DRAGABLE = itemType.ToString() + "Finished";

        int valor = PlayerPrefs.GetInt(KEY_DRAGABLE, 0);
        Debug.Log(KEY_DRAGABLE + " = " + valor);

        if (valor == 1)
        {
            isDragable = false;
            Debug.Log("Bloqueado: " + itemType);

            canvasGroup.alpha = 0.5f;
            canvasGroup.blocksRaycasts = false;
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log("PointerDown");
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if(!isDragable) return;

        Debug.Log("BeginDrag");

        originalPosition = rectTransform.anchoredPosition;
        originalParent = transform.parent;
        droppedOnSlot = false;

        canvasGroup.alpha = 0.6f;
        canvasGroup.blocksRaycasts = false;

        transform.SetParent(canvas.transform);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragable) return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform,
            eventData.position,
            canvas.worldCamera,
            out Vector2 localPoint
        );

        rectTransform.localPosition = localPoint;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!isDragable) return;

        Debug.Log("EndDrag");

        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;

        if (!droppedOnSlot)
        {
            transform.SetParent(originalParent);
            rectTransform.anchoredPosition = originalPosition;
        }
    }

    public void SetDroppedOnSlot()
    {
        droppedOnSlot = true;
    }

    public bool GetIsDragable()
    {
        return isDragable;
    }
}
