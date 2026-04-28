using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Networking;
using System.Collections;
using Newtonsoft.Json;

public class MedicineGameControler : MonoBehaviour
{
    [Header("Inicio")]
    public GameObject panelInicio;
    public float tiempoInicio = 2f;

    [Header("UI")]
    public TextMeshProUGUI textoPuntos;
    public Image[] livesImage;
    public Sprite vidaPerdida;

    [Header("Gameplay")]
    public int vidas = 3;

    private int vidasActuales;
    private int puntos = 0;

    private Keyboard keyboard;

    private LetraUI letraActual;

    [Header("Victoria")]
    public int puntosParaGanar = 10;
    public GameObject panelResultado;
    public TextMeshProUGUI textoResultado;

    [Header("Sonido")]
    public SoundManager soundManager;

    void Start()
    {
        keyboard = Keyboard.current;
        vidasActuales = vidas;

        ActualizarUI();

        Time.timeScale = 0f;
        StartCoroutine(InicioCoroutine());
    }

    void Update()
    {
        if (keyboard == null || letraActual == null) return;

        DetectarTecla();
    }

    public void RegistrarLetra(LetraUI letra)
    {
        letraActual = letra;
    }

    void DetectarTecla()
    {
        foreach (KeyControl key in keyboard.allKeys)
        {
            if (key.wasPressedThisFrame)
            {
                string tecla = key.displayName.ToUpper();

                if (tecla.Length == 1 && char.IsLetter(tecla[0]))
                {
                    if (tecla == letraActual.GetLetra())
                    {
                        letraActual.Acierto();
                        puntos++;
                        ActualizarUI();
                        soundManager.PlayDing();

                        if (puntos >= puntosParaGanar)
                        {
                            GanarJuego();
                        }
                    }
                    else
                    {
                        letraActual.Fallo();
                        FalloGeneral();
                    }

                    letraActual = null;
                    break;
                }
            }
        }
    }

    public void FalloLetra(LetraUI letra)
    {
        if (letra != letraActual) return;

        letra.Fallo();
        letraActual = null;

        FalloGeneral();
    }

    void FalloGeneral()
    {
        soundManager.PlayError();

        vidasActuales--;
        ActualizarVidasVisual();

        if (vidasActuales <= 0)
        {
            GameOver();
        }
    }

    void ActualizarUI()
    {
        textoPuntos.text = "Puntos: " + puntos;
    }

    void ActualizarVidasVisual()
    {
        if (vidasActuales >= 0 && vidasActuales < livesImage.Length)
        {
            livesImage[vidasActuales].sprite = vidaPerdida;
        }
    }

    void GameOver()
    {
        Time.timeScale = 0;

        if (panelResultado != null)
            panelResultado.SetActive(true);

        if (textoResultado != null)
            textoResultado.text = "PERDISTE";
    }

    void GanarJuego()
    {
        Time.timeScale = 0;

        if (panelResultado != null)
            panelResultado.SetActive(true);

        if (textoResultado != null)
            textoResultado.text = "¡GANASTE!\nPuntos: " + puntos;

        puntos += PlayerPrefs.GetInt("PuntosRescateAnimal",0);
        PlayerPrefs.SetInt("PuntosRescateAnimal",puntos);
        PlayerPrefs.SetInt("MedicinaFinished",1);
        PlayerPrefs.Save();

        soundManager.PlayBell();

        if (AnimalProgress.instance != null)
        {
            AnimalProgress.instance.SumarVida(1);
        }

        StartCoroutine(UnlockAchievement(4));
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
        string JSONurl = $"https://aposporic-lelah-microclimatic.ngrok-free.dev/oscar/achievement/{_id}/4";

        UnityWebRequest web = UnityWebRequest.PostWwwForm(JSONurl, "");
        web.SetRequestHeader("Content-Type", "application/json");
        web.SetRequestHeader("ngrok-skip-browser-warning", "true");
        web.certificateHandler = new ForceAcceptAllOscar();
        yield return web.SendWebRequest();
        Debug.Log(web.error);
    }
}