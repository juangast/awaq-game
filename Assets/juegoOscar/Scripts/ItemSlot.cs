using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class ItemSlot : MonoBehaviour, IDropHandler
{
    [System.Serializable]
    public class ItemScenePair
    {
        public DragDrop.ItemType item;
        public string sceneName;
    }

    // 🔥 Lista de relaciones objeto → escena
    public ItemScenePair[] mappings;

    public void OnDrop(PointerEventData eventData)
    {
        Debug.Log("Drop");

        if (eventData.pointerDrag != null)
        {
            DragDrop drag = eventData.pointerDrag.GetComponent<DragDrop>();

            if (drag != null)
            {
                RectTransform dragged = drag.GetComponent<RectTransform>();

                // Colocar en el slot
                dragged.SetParent(transform);
                dragged.anchoredPosition = Vector2.zero;

                drag.SetDroppedOnSlot();

                // 🔥 Buscar qué escena corresponde
                foreach (ItemScenePair pair in mappings)
                {
                    if (pair.item == drag.itemType)
                    {
                        Debug.Log("Cambiando a escena: " + pair.sceneName);
                        SceneManager.LoadScene(pair.sceneName);
                        return;
                    }
                }

                Debug.Log("No hay escena asignada para este objeto");
            }
        }
    }
}
