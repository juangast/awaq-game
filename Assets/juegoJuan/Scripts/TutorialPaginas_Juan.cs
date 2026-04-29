using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TutorialPaginas_Juan : MonoBehaviour
{
    public TextMeshProUGUI textoTutorial;
    public Button botonSiguiente;
    public TextMeshProUGUI textoBoton;
    [TextArea(5, 20)] public string[] paginas;
    public string textoBotonSiguiente = "Siguiente";
    public string textoBotonAnterior = "Anterior";

    private int paginaActual = 0;

    void Start()
    {
        paginaActual = 0;
        MostrarPagina();

        if (botonSiguiente != null)
        {
            botonSiguiente.onClick.RemoveAllListeners();
            botonSiguiente.onClick.AddListener(Avanzar);
        }
    }

    void MostrarPagina()
    {
        if (paginas == null || paginas.Length == 0) return;
        if (textoTutorial == null) return;

        textoTutorial.text = paginas[paginaActual];

        if (textoBoton != null)
        {
            bool ultima = paginaActual == paginas.Length - 1;
            textoBoton.text = ultima ? textoBotonAnterior : textoBotonSiguiente;
        }
    }

    public void Avanzar()
    {
        if (paginas == null || paginas.Length == 0) return;

        if (paginaActual < paginas.Length - 1)
            paginaActual++;
        else
            paginaActual = 0;

        MostrarPagina();
    }
}
