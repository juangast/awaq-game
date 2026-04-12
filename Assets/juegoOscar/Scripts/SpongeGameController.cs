using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class SpongeGameController : MonoBehaviour
{
    public static SpongeGameController instance;

    private int puntos = 0;
    public TextMeshProUGUI textoPuntos;

    public float tiempo = 30f;
    public TextMeshProUGUI textoTiempo;

    public GameObject panelResultado;
    public TextMeshProUGUI textoResultado;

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

    // 🧽 Cuando limpias una partícula
    public void ParticulaLimpiada(int puntosGanados)
    {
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

        int puntosGlobales = PlayerPrefs.GetInt("PuntosRescateAnimal",0);
        puntosGlobales += puntos;
        PlayerPrefs.SetInt("PuntosRescateAnimal",puntosGlobales);
        PlayerPrefs.Save();

        Time.timeScale = 0f;

        MostrarResultado(true);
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
        }
        else
        {
            textoResultado.text = "PERDISTE\nPuntos: " + puntos;
        }
    }

    public void RegresarAEscena()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("RescateAnimalEscena");
    }
}
