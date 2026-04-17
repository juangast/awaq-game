using UnityEngine;
using UnityEngine.InputSystem;

public class PathFollower : MonoBehaviour
{
    public PathGenerator generator;
    public LineDrawer lineDrawer;
    public PathVisualizer visualizer;

    public AudioSource audioSource;

    public float distanciaMaxima = 1f;

    private Transform[] puntos;
    private int puntoActual = 0;

    private bool juegoActivo = false;
    private bool empezo = false;

    void Start()
    {
        puntos = generator.GenerarCaminoCentro();

        visualizer.DibujarCamino(puntos);

        lineDrawer.ResetLine();

        puntoActual = 0;
        empezo = false;

        juegoActivo = true;
    }

    void Update()
    {
        if (!juegoActivo) return;
        if (Mouse.current == null) return;

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        if (puntoActual >= puntos.Length) return;

        Transform objetivo = puntos[puntoActual];
        float distancia = Vector2.Distance(mousePos, objetivo.position);

        // Esperar inicio
        if (!empezo)
        {
            if (distancia < distanciaMaxima)
            {
                empezo = true;

                lineDrawer.AddPoint(objetivo.position);
                puntos[puntoActual].gameObject.SetActive(false);

                puntoActual++;

                VendaGameController.instance.SumarPunto();

                if (!audioSource.isPlaying)
                    audioSource.Play();
            }
            return;
        }

        // Dibujar
        lineDrawer.UpdateLastPoint(mousePos);

        if (!audioSource.isPlaying)
            audioSource.Play();

        if (distancia < distanciaMaxima)
        {
            lineDrawer.AddPoint(objetivo.position);
            puntos[puntoActual].gameObject.SetActive(false);

            puntoActual++;

            VendaGameController.instance.SumarPunto();

            if (puntoActual >= puntos.Length)
            {
                juegoActivo = false;
                audioSource.Stop();
                VendaGameController.instance.Ganar();
            }
        }
        else
        {
            if (distancia > distanciaMaxima * 2f)
            {
                juegoActivo = false;
                audioSource.Stop();
                VendaGameController.instance.Perder();
            }
        }
    }
}

