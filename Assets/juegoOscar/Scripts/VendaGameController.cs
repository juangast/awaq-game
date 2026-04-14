using UnityEngine;
using TMPro;

public class VendaGameController : MonoBehaviour
{
    [Header("Generación del camino")]
    public int numeroPuntos = 12;
    public float distanciaEntrePuntos = 1.2f;
    public float variacion = 0.5f;

    public GameObject puntoPrefab;
    public Transform contenedorPuntos;

    [Header("Gameplay")]
    public float distanciaMaxima = 1.0f;
    public int puntoActual = 0;
    public bool juegoActivo = false;

    [Header("UI")]
    public TextMeshProUGUI textoEstado;

    private Transform[] puntos;

    void Start()
    {
        GenerarCamino();
        juegoActivo = true;
    }

    void Update()
    {
        if (!juegoActivo) return;

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Transform objetivo = puntos[puntoActual];

        float distancia = Vector2.Distance(mousePos, objetivo.position);

        // Si llega al punto correcto
        if (distancia < distanciaMaxima)
        {
            SiguientePunto();
        }
        else
        {
            // Si se aleja demasiado del punto actual
            if (distancia > distanciaMaxima * 2f)
            {
                Perder();
                return;
            }

            // Evitar saltarse puntos
            for (int i = puntoActual + 1; i < puntos.Length; i++)
            {
                float dist = Vector2.Distance(mousePos, puntos[i].position);

                if (dist < distanciaMaxima)
                {
                    Perder();
                    return;
                }
            }
        }
    }

    void GenerarCamino()
    {
        puntos = new Transform[numeroPuntos];

        Vector3 posicionActual = Vector3.zero;

        for (int i = 0; i < numeroPuntos; i++)
        {
            // Dirección base hacia la derecha
            Vector3 direccionBase = Vector3.right;

            Vector3 direccionFinal = new Vector3(
                direccionBase.x + Random.Range(-variacion, variacion),
                direccionBase.y + Random.Range(-variacion, variacion),
                0
            ).normalized;

            Vector3 nuevaPos = posicionActual + direccionFinal * distanciaEntrePuntos;

            GameObject punto = Instantiate(puntoPrefab, nuevaPos, Quaternion.identity, contenedorPuntos);

            puntos[i] = punto.transform;

            posicionActual = nuevaPos;
        }
    }

    void SiguientePunto()
    {
        puntoActual++;

        if (puntoActual >= puntos.Length)
        {
            Ganar();
        }
    }

    void Ganar()
    {
        juegoActivo = false;
        textoEstado.text = "¡Vendaje completado!";
    }

    void Perder()
    {
        juegoActivo = false;
        textoEstado.text = "Fallaste el vendaje";
    }
}

