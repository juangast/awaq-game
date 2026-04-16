using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class SprayGameController : MonoBehaviour
{
    public static SprayGameController instance;

    public int waspsParaGanar = 10;

    public float tiempo = 20f;
    public TextMeshProUGUI textoTiempo;

    private int eliminadas = 0;
    private bool juegoTerminado = false;

    public int puntos = 0;
    public int puntosPorWasp = 10;
    public TextMeshProUGUI textoPuntos;

    public GameObject panelResultado;
    public TextMeshProUGUI textoResultado;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        ActualizarPuntos();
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

        puntos += puntosPorWasp;
        ActualizarPuntos();

        if (eliminadas >= waspsParaGanar)
        {
            Ganar();
        }
    }

    void ActualizarPuntos()
    {
        textoPuntos.text = $"Puntos: {puntos}";
    }

    void Ganar()
    {
        juegoTerminado = true;

        Debug.Log("GANASTE");

        textoResultado.text = "¡GANASTE!\nPuntos: " + puntos;
        panelResultado.SetActive(true);

        Time.timeScale = 0f;

        if (AnimalProgress.instance != null)
        {
            AnimalProgress.instance.SumarVida(1);
        }
    }

    void Perder()
    {
        juegoTerminado = true;

        Debug.Log("PERDISTE");

        textoResultado.text = "PERDISTE\nPuntos: " + puntos;
        panelResultado.SetActive(true);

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

    public void RegresarAEscena()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("RescateAnimalEscena");
    }
}