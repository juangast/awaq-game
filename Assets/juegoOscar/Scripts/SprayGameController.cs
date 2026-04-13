using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class SprayGameController : MonoBehaviour
{
    public static SprayGameController instance;

    public int waspsParaGanar = 10;

    public float tiempo = 20f;
    public TextMeshProUGUI textoTiempo;

    private int eliminadas = 0;
    private bool juegoTerminado = false;

    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        if (juegoTerminado) return;

        tiempo -= Time.deltaTime;
        textoTiempo.text = "Tiempo: " + Mathf.Ceil(tiempo);

        if (tiempo <= 0)
        {
            Perder();
        }

        DetectarClick();
    }

    public void WaspEliminada()
    {
        if (juegoTerminado) return;

        eliminadas++;

        if (eliminadas >= waspsParaGanar)
        {
            Ganar();
        }
    }

    void Ganar()
    {
        juegoTerminado = true;
        Debug.Log("GANASTE");
        Time.timeScale = 0f;
    }

    void Perder()
    {
        juegoTerminado = true;
        Debug.Log("PERDISTE");
        Time.timeScale = 0f;
    }

    void DetectarClick()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

            if (hit.collider != null)
            {
                Wasp wasp = hit.collider.GetComponent<Wasp>();

                if (wasp != null)
                {
                    wasp.Morir();
                }
            }
        }
    }
}

