using UnityEngine;
using UnityEngine.SceneManagement;

public class AnimalProgress : MonoBehaviour
{
    public static AnimalProgress instance;

    [Header("Configuración")]
    public int vidaMaxima = 5;
    public int vidaActual;

    private const string KEY_VIDA = "ANIMAL_VIDA";

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        CargarProgreso();
    }

    public void SumarVida(int cantidad)
    {
        if (vidaActual >= vidaMaxima) return;

        vidaActual += cantidad;

        if (vidaActual > vidaMaxima)
            vidaActual = vidaMaxima;

        GuardarProgreso();

        Debug.Log("Vida actual: " + vidaActual);

        if (vidaActual >= vidaMaxima)
        {
            GanarJuego();
        }
    }

    public void GuardarProgreso()
    {
        PlayerPrefs.SetInt(KEY_VIDA, vidaActual);
        PlayerPrefs.Save();
    }

    public void CargarProgreso()
    {
        vidaActual = PlayerPrefs.GetInt(KEY_VIDA, 0);
    }

    public float ObtenerPorcentaje()
    {
        return (float)vidaActual / vidaMaxima;
    }

    void GanarJuego()
    {
        Debug.Log("¡Animal completamente curado!");

        SceneManager.LoadScene("VictoriaRescateAnimal");
    }
}