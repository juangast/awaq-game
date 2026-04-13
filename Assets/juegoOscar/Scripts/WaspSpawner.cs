using UnityEngine;

public class WaspSpawner : MonoBehaviour
{
    public GameObject waspPrefab;

    public int maxWasps = 10;
    public float tiempoEntreSpawn = 1.5f;

    private int waspsActivas = 0;

    void Start()
    {
        InvokeRepeating(nameof(SpawnWasp), 0f, tiempoEntreSpawn);
    }

    void SpawnWasp()
    {
        if (waspsActivas >= maxWasps) return;

        Vector2 posicion = new Vector2(
            Random.Range(-8f, 8f),
            Random.Range(-4f, 4f)
        );

        GameObject w = Instantiate(waspPrefab, posicion, Quaternion.identity);

        waspsActivas++;

        Wasp wasp = w.GetComponent<Wasp>();
        wasp.OnDie += WaspMuerta;
    }

    void WaspMuerta()
    {
        waspsActivas--;
    }
}
