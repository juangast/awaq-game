using UnityEngine;
using UnityEngine.EventSystems;

public class EfectoHoverAaron : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Configuración del efecto")]
    public float escalaHover = 1.25f;
    public float velocidadTransicion = 10f;

    private Vector3 escalaNormal;
    private Vector3 escalaObjetivo;
    private RectTransform rectTransform;
    private int indiceSiblingOriginal;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        escalaNormal = rectTransform.localScale;
        escalaObjetivo = escalaNormal;
        indiceSiblingOriginal = rectTransform.GetSiblingIndex();
    }

    private void Update()
    {
        rectTransform.localScale = Vector3.Lerp(rectTransform.localScale, escalaObjetivo, Time.unscaledDeltaTime * velocidadTransicion);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        escalaObjetivo = escalaNormal * escalaHover;
        rectTransform.SetAsLastSibling();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        escalaObjetivo = escalaNormal;
        rectTransform.SetSiblingIndex(indiceSiblingOriginal);
    }

    private void OnDisable()
    {
        rectTransform.localScale = escalaNormal;
        escalaObjetivo = escalaNormal;
    }
}
