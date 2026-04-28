using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Networking;
using TMPro;
using System.Collections;
using Newtonsoft.Json;

public class VendaGameController : MonoBehaviour
{
    public static VendaGameController instance;

    [Header("Inicio")]
    public GameObject panelInicio;
    public float tiempoInicio = 2f; // cuánto dura el panel

    [Header("UI")]
    public GameObject panelResultado;
    public TextMeshProUGUI textoResultado;
    public TextMeshProUGUI textoPuntos;

    [Header("Sound")]
    public SoundManager soundManager;

    private int puntos = 0;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        panelResultado.SetActive(false);

        Time.timeScale = 0f;
        StartCoroutine(InicioCoroutine());
    }

    public void SumarPunto()
    {
        puntos += 10;
    }

    public void Ganar()
    {
        panelResultado.SetActive(true);
        textoResultado.text = "¡Vendaje completado!\nPuntos: " + puntos;

        puntos += PlayerPrefs.GetInt("PuntosRescateAnimal",0);
        PlayerPrefs.SetInt("PuntosRescateAnimal",puntos);
        PlayerPrefs.SetInt("VendasFinished",1);
        PlayerPrefs.Save();

        textoPuntos.text = "Puntos: " + puntos;

        soundManager.PlayBell();

        if (AnimalProgress.instance != null)
        {
            AnimalProgress.instance.SumarVida(1);
        }

        StartCoroutine(UnlockAchievement(4));
    }

    public void Perder()
    {
        panelResultado.SetActive(true);
        textoResultado.text = "Fallaste el vendaje";
        textoPuntos.text = "Puntos: " + puntos;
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
        string JSONurl = $"https://aposporic-lelah-microclimatic.ngrok-free.dev/oscar/achievement/{_id}/5";

        UnityWebRequest web = UnityWebRequest.PostWwwForm(JSONurl, "");
        web.SetRequestHeader("Content-Type", "application/json");
        web.SetRequestHeader("ngrok-skip-browser-warning", "true");
        web.certificateHandler = new ForceAcceptAllOscar();
        yield return web.SendWebRequest();
        Debug.Log(web.error);
    }
}