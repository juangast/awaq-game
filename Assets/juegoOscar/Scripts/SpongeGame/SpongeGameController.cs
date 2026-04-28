using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.Networking;
using Newtonsoft.Json;

public class SpongeGameController : MonoBehaviour
{
    public static SpongeGameController instance;

    [Header("Inicio")]
    public GameObject panelInicio;
    public float tiempoInicio = 2f; // cuánto dura el panel

    [Header("Puntos")]
    private int puntos = 0;
    public TextMeshProUGUI textoPuntos;

    [Header("Tiempo")]
    public float tiempo = 30f;
    public TextMeshProUGUI textoTiempo;

    [Header("Resultados")]
    public GameObject panelResultado;
    public TextMeshProUGUI textoResultado;

    [Header("Sonido")]
    public SoundManager soundManager;

    [Header("Particulas")]
    public int totalParticulas = 15; // cuántas se generaron
    private int particulasRestantes;

    private bool juegoTerminado = false;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        particulasRestantes = totalParticulas;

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
            tiempo = 0;
            Perder();
        }
    }

    public void ParticulaLimpiada(int puntosGanados)
    {
        soundManager.PlayScrub();

        puntos += puntosGanados;
        textoPuntos.text = "Puntos: " + puntos;

        particulasRestantes--;

        if (particulasRestantes <= 0)
        {
            Ganar();
        }
    }

    void Ganar()
    {
        juegoTerminado = true;

        Time.timeScale = 0f;

        MostrarResultado(true);

        soundManager.PlayBell();

        if (AnimalProgress.instance != null)
        {
            AnimalProgress.instance.SumarVida(1);
        }

        StartCoroutine(UnlockAchievement(4));
    }

    void Perder()
    {
        juegoTerminado = true;

        Time.timeScale = 0f;

        MostrarResultado(false);
    }

    void MostrarResultado(bool gano)
    {
        panelResultado.SetActive(true);

        if (gano)
        {
            textoResultado.text = "¡GANASTE!\nPuntos: " + puntos;

            puntos += PlayerPrefs.GetInt("PuntosRescateAnimal",0);
            PlayerPrefs.SetInt("PuntosRescateAnimal",puntos);
            PlayerPrefs.SetInt("EsponjaFinished",1);
            PlayerPrefs.Save();
        }
        else
        {
            textoResultado.text = "PERDISTE";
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
        string JSONurl = $"https://aposporic-lelah-microclimatic.ngrok-free.dev/oscar/achievement/{_id}/2";

        UnityWebRequest web = UnityWebRequest.PostWwwForm(JSONurl, "");
        web.SetRequestHeader("Content-Type", "application/json");
        web.SetRequestHeader("ngrok-skip-browser-warning", "true");
        web.certificateHandler = new ForceAcceptAllOscar();
        yield return web.SendWebRequest();
        Debug.Log(web.error);
    }
}
