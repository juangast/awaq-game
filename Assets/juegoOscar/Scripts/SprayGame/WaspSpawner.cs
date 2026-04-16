using UnityEngine;

public class WaspSpawner : MonoBehaviour
{
    public GameObject waspPrefab;
    private int cantidad;

    void Start()
    {
        cantidad = SprayGameController.instance.waspsParaGanar;
        
        for (int i = 0; i < cantidad; i++)
        {
            SpawnWasp();
        }
    }

    void SpawnWasp()
    {
        Vector2 posicion = Camera.main.ViewportToWorldPoint(new Vector2(
            Random.Range(0.1f, 0.9f),
            Random.Range(0.1f, 0.9f)
        ));

        Instantiate(waspPrefab, posicion, Quaternion.identity);
    }
}
