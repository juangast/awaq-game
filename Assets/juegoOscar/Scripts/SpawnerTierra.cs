using UnityEngine;
using System.Collections.Generic;

public class SpawnerTierra : MonoBehaviour
{
    public GameObject tierraPrefab;
    private int cantidad;
    public float radioMinimo = 0.5f; // distancia mínima entre tierras

    public Transform esponja;
    public float distanciaMinimaEsponja = 1.5f;

    public float uiMinY = 3.5f;

    private List<Vector2> posicionesUsadas = new List<Vector2>();

    void Start()
    {
        if (SpongeGameController.instance != null)
        {
            cantidad = SpongeGameController.instance.totalParticulas;
            GenerarTierra(cantidad);
        }
    }

    void GenerarTierra(int cantidad)
    {
        Camera cam = Camera.main;

        float altura = cam.orthographicSize;
        float ancho = altura * cam.aspect;

        int intentosMaximos = 100;

        for (int i = 0; i < cantidad; i++)
        {
            bool posicionValida = false;
            Vector2 nuevaPos = Vector2.zero;

            int intentos = 0;

            while (!posicionValida && intentos < intentosMaximos)
            {
                float x = Random.Range(-ancho, ancho);
                float y = Random.Range(-altura, altura);

                nuevaPos = new Vector2(x, y);

                posicionValida = true;

                // Evitar esponja
                if (Vector2.Distance(nuevaPos, esponja.position) < distanciaMinimaEsponja)
                {
                    posicionValida = false;
                }

                // Evitar UI
                if (nuevaPos.y > uiMinY)
                {
                    posicionValida = false;
                }

                // Evitar encimarse
                foreach (Vector2 pos in posicionesUsadas)
                {
                    if (Vector2.Distance(nuevaPos, pos) < radioMinimo)
                    {
                        posicionValida = false;
                        break;
                    }
                }

                intentos++;
            }

            if (posicionValida)
            {
                Instantiate(tierraPrefab, nuevaPos, Quaternion.identity);
                posicionesUsadas.Add(nuevaPos);
            }
        }
    }
}

