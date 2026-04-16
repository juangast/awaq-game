using UnityEngine;

public class LetterSpawner : MonoBehaviour
{
    public GameObject letraPrefab;
    public RectTransform areaSpawn;

    public float tiempoEntreLetras = 1.5f;

    private float timer;

    public MedicineGameControler gameController;

    private bool hayLetraActiva = false;

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0 && !hayLetraActiva)
        {
            SpawnLetra();
        }
    }

    void SpawnLetra()
    {
        GameObject obj = Instantiate(letraPrefab, areaSpawn);

        RectTransform rect = obj.GetComponent<RectTransform>();

        float x = Random.Range(-areaSpawn.rect.width / 2, areaSpawn.rect.width / 2);
        float y = Random.Range(-areaSpawn.rect.height / 2, areaSpawn.rect.height / 2);

        rect.anchoredPosition = new Vector2(x, y);

        string letra = ((char)Random.Range(65, 91)).ToString();

        LetraUI letraUI = obj.GetComponent<LetraUI>();
        letraUI.Inicializar(letra, gameController);

        gameController.RegistrarLetra(letraUI);

        hayLetraActiva = true;
        timer = tiempoEntreLetras;
    }

    public void LetraDestruida()
    {
        hayLetraActiva = false;
    }
}