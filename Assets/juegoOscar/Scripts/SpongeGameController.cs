using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SpongeGameController : MonoBehaviour
{
    public static SpongeGameController instance;

    private int puntos = 0;
    public TextMeshProUGUI textoPuntos;

    public float tiempo = 30f;
    public TextMeshProUGUI textoTiempo;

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

        int puntosGlobales = PlayerPrefs.GetInt("PuntosRescateAnimal");
        puntosGlobales += puntos;
        PlayerPrefs.SetInt("PuntosRescateAnimal",puntosGlobales);

        Time.timeScale = 0f;
    }

    void Perder()
    {
        juegoTerminado = true;

        Debug.Log("Perdiste");

        Time.timeScale = 0f;
    }
}
