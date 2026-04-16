using UnityEngine;
using TMPro;

public class LetraUI : MonoBehaviour
{
    public TextMeshProUGUI texto;

    private string letra;
    private float tiempo;

    public float tiempoMax = 2f;

    public MedicineGameControler gameController;

    private LetterSpawner spawner;

    public void Inicializar(string nuevaLetra, MedicineGameControler controller)
    {
        spawner = FindAnyObjectByType<LetterSpawner>();

        letra = nuevaLetra;
        texto.text = letra;
        gameController = controller;

        tiempo = tiempoMax;
        texto.color = Color.white;
    }

    void Update()
    {
        tiempo -= Time.deltaTime;

        if (tiempo <= 0)
        {
            gameController.FalloLetra(this);
        }
    }

    public void Acierto()
    {
        texto.color = Color.green;

        if (spawner != null)
            spawner.LetraDestruida();

        Destroy(gameObject, 0.1f);
    }

    public void Fallo()
    {
        texto.color = Color.red;

        if (spawner != null)
            spawner.LetraDestruida();

        Destroy(gameObject, 0.1f);
    }

    public string GetLetra()
    {
        return letra;
    }
}
