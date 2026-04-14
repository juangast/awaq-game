using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class VendaGameController : MonoBehaviour
{
    [Header("Generación del camino")]
    public int numeroPuntos = 12;
    public float distanciaEntrePuntos = 1.2f;
    public float variacion = 0.5f;

    public GameObject puntoPrefab;
    public Transform contenedorPuntos;

    [Header("Límites de pantalla")]
    public float minX = -7f;
    public float maxX = 7f;
    public float minY = -4f;
    public float maxY = 4f;

    [Header("Gameplay")]
    public float distanciaMaxima = 1.0f;
    public int puntoActual = 0;
    public bool juegoActivo = false;

    [Header("UI")]
    public TextMeshProUGUI textoEstado;

    private Transform[] puntos;
    private bool empezo = false;

    void Start()
    {
        GenerarCamino();
        juegoActivo = true;
    }

    void Update()
    {
        if (!juegoActivo) return;
        if (Mouse.current == null) return;

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        // Seguridad
        if (puntoActual >= puntos.Length) return;

        Transform objetivo = puntos[puntoActual];
        float distancia = Vector2.Distance(mousePos, objetivo.position);

        //Espera a que el jugador toque el primer punto
        if (!empezo)
        {
            if (distancia < distanciaMaxima)
            {
                empezo = true;
            }
            return;
        }

        //Gameplay normal
        if (distancia < distanciaMaxima)
        {
            SiguientePunto();
        }
        else
        {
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

        Vector3 posicionActual = new Vector3(minX + 1f, 0f, 0f);

        for (int i = 0; i < numeroPuntos; i++)
        {
            Vector3 nuevaPos = posicionActual;
            int intentos = 0;

            do
            {
                Vector3 direccionBase = Vector3.right;

                Vector3 direccionFinal = new Vector3(
                    direccionBase.x,
                    direccionBase.y + Random.Range(-variacion, variacion),
                    0
                ).normalized;

                nuevaPos = posicionActual + direccionFinal * distanciaEntrePuntos;

                intentos++;

            } while (
                (nuevaPos.x < minX || nuevaPos.x > maxX || nuevaPos.y < minY || nuevaPos.y > maxY)
                && intentos < 10
            );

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

        if (textoEstado != null)
            textoEstado.text = "¡Vendaje completado!";
    }

    void Perder()
    {
        juegoActivo = false;

        if (textoEstado != null)
            textoEstado.text = "Fallaste el vendaje";
    }

    //Debug visual en escena
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Vector3 centro = new Vector3((minX + maxX) / 2, (minY + maxY) / 2, 0);
        Vector3 tamaño = new Vector3(maxX - minX, maxY - minY, 0);

        Gizmos.DrawWireCube(centro, tamaño);
    }
}