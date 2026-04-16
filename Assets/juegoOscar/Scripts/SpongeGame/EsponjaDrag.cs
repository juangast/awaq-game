using UnityEngine;
using UnityEngine.InputSystem;

public class EsponjaDrag : MonoBehaviour
{
    private bool isDragging = false;

    void Update()
    {
        // Cuando presionas click
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

            if (hit.collider != null && hit.collider.gameObject == gameObject)
            {
                isDragging = true;
            }
        }

        // Cuando sueltas click
        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            isDragging = false;
        }

        // Mientras arrastras
        if (isDragging)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            mousePos.z = 0f;
            transform.position = mousePos;
        }
    }

    // Limpiar manchas
    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Mancha"))
        {
            Destroy(other.gameObject);
            SpongeGameController.instance.ParticulaLimpiada(10);
        }
    }
}
