using UnityEngine;

public class PathGenerator : MonoBehaviour
{
    public int cantidadPuntos = 12;
    public float distanciaEntrePuntos = 1f;
    public float variacion = 0.6f;

    public float margenX = 7f;
    public float margenY = 4f;

    public GameObject prefabPunto;
    public Transform contenedor;

    public Transform[] GenerarCaminoCentro()
    {
        Transform[] puntos = new Transform[cantidadPuntos];

        // 📍 Centro de pantalla
        Vector2 posicionActual = Vector2.zero;

        // dirección inicial hacia la derecha
        Vector2 direccion = Vector2.right;

        for (int i = 0; i < cantidadPuntos; i++)
        {
            GameObject obj = Instantiate(prefabPunto, posicionActual, Quaternion.identity, contenedor);
            puntos[i] = obj.transform;

            // 🔥 dirección con ruido suave (tipo herida)
            direccion += new Vector2(
                Random.Range(-variacion, variacion),
                Random.Range(-variacion, variacion)
            );

            direccion = direccion.normalized;

            Vector2 siguientePos = posicionActual + direccion * distanciaEntrePuntos;

            // 🔒 mantener dentro de pantalla
            siguientePos.x = Mathf.Clamp(siguientePos.x, -margenX, margenX);
            siguientePos.y = Mathf.Clamp(siguientePos.y, -margenY, margenY);

            posicionActual = siguientePos;
        }

        return puntos;
    }
}