using UnityEngine;
using UnityEngine.SceneManagement;

public class AnimalProgress : MonoBehaviour
{
    public static AnimalProgress instance;

    [Header("Configuración")]
    public int vidaMaxima = 5;
    public int VidaStart;
    private int vidaActual;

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
        PlayerPrefs.DeleteKey("VendasFinished");
        PlayerPrefs.DeleteKey("EsponjaFinished");
        PlayerPrefs.DeleteKey("RociadorFinished");
        PlayerPrefs.DeleteKey("MedicinaFinished");
        PlayerPrefs.DeleteKey(KEY_VIDA);

        CargarProgreso();

        if (instance.vidaActual >= instance.vidaMaxima)
        {
            Invoke(nameof(GanarJuego), 1f); // pequeño delay opcional
        }
    }

    public void SumarVida(int cantidad)
    {
        if (vidaActual >= vidaMaxima) return;

        vidaActual += cantidad;

        if (vidaActual > vidaMaxima)
            vidaActual = vidaMaxima;

        GuardarProgreso();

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
        if (!PlayerPrefs.HasKey(KEY_VIDA))
        {
            vidaActual = VidaStart;
            PlayerPrefs.SetInt(KEY_VIDA, vidaActual);
        }
        else
        {
            vidaActual = PlayerPrefs.GetInt(KEY_VIDA);
        }
    }

    public float ObtenerPorcentaje()
    {
        return (float)vidaActual / vidaMaxima;
    }

    void GanarJuego()
    {
        SceneManager.LoadScene("VictoriaRescateAnimal");
    }
}