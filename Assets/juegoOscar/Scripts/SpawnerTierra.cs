using UnityEngine;
using System.Collections.Generic;

public class SpawnerTierra : MonoBehaviour
{
    public GameObject tierraPrefab;
    public int cantidad = 15;
    public float radioMinimo = 0.5f; // distancia mínima entre tierras

    private List<Vector2> posicionesUsadas = new List<Vector2>();

    void Start()
    {
        GenerarTierra();
    }

    void GenerarTierra()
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

                // Verificar que no se encime con otras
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

