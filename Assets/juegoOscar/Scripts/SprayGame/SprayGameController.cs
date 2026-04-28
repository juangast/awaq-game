using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;
using UnityEngine.Networking;
using Newtonsoft.Json;

public class SprayGameController : MonoBehaviour
{
    public static SprayGameController instance;

    public int waspsParaGanar = 10;

    [Header("Inicio")]
    public GameObject panelInicio;
    public float tiempoInicio = 2f; // cuánto dura el panel

    [Header("Tiempo")]
    public float tiempo = 20f;
    public TextMeshProUGUI textoTiempo;

    private int eliminadas = 0;
    private bool juegoTerminado = false;

    [Header("Puntos")]
    public int puntos = 0;
    public int puntosPorWasp = 10;
    public TextMeshProUGUI textoPuntos;

    [Header("Resultado")]
    public GameObject panelResultado;
    public TextMeshProUGUI textoResultado;

    [Header("Sonido")]
    public SoundManager soundManager;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        ActualizarPuntos();

        Time.timeScale = 0f;
        StartCoroutine(InicioCoroutine());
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

        soundManager.PlaySpray();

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

        textoResultado.text = "¡GANASTE!\nPuntos: " + puntos;

        puntos += PlayerPrefs.GetInt("PuntosRescateAnimal",0);
        PlayerPrefs.SetInt("PuntosRescateAnimal",puntos);
        PlayerPrefs.SetInt("RociadorFinished",1);
        PlayerPrefs.Save();

        soundManager.PlayBell();

        panelResultado.SetActive(true);

        Time.timeScale = 0f;

        if (AnimalProgress.instance != null)
        {
            AnimalProgress.instance.SumarVida(1);
        }

        StartCoroutine(UnlockAchievement(4));
    }

    void Perder()
    {
        juegoTerminado = true;

        textoResultado.text = "PERDISTE" ;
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
        StartCoroutine(RegresarCoroutine());
    }

    IEnumerator RegresarCoroutine()
    {
        soundManager.PlayClick();

        yield return new WaitForSecondsRealtime(0.2f);

        Time.timeScale = 1f;
        SceneManager.LoadScene("RescateAnimalEscena");
    }

    IEnumerator InicioCoroutine()
    {
        panelInicio.SetActive(true);

        yield return new WaitForSecondsRealtime(tiempoInicio);

        panelInicio.SetActive(false);
        Time.timeScale = 1f; // inicia el juego
    }

    IEnumerator UnlockAchievement(int _id)
    {
        string JSONurl = $"https://aposporic-lelah-microclimatic.ngrok-free.dev/oscar/achievement/{_id}/3";

        UnityWebRequest web = UnityWebRequest.PostWwwForm(JSONurl, "");
        web.SetRequestHeader("Content-Type", "application/json");
        web.SetRequestHeader("ngrok-skip-browser-warning", "true");
        web.certificateHandler = new ForceAcceptAllOscar();
        yield return web.SendWebRequest();
        Debug.Log(web.error);
    }
}