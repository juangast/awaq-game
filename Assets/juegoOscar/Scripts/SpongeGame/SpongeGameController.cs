using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class SpongeGameController : MonoBehaviour
{
    public static SpongeGameController instance;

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

        Debug.Log("¡Ganaste!");

        Time.timeScale = 0f;

        MostrarResultado(true);

        if (AnimalProgress.instance != null)
        {
            AnimalProgress.instance.SumarVida(1);
        }
    }

    void Perder()
    {
        juegoTerminado = true;

        Debug.Log("Perdiste");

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
}
