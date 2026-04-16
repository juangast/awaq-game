using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    public Image barraVida;

    void OnEnable()
    {
        UpdateUI();
    }

    void Update()
    {
        UpdateUI();
    }

    public void UpdateUI()
    {
        if (AnimalProgress.instance == null) return;

        float porcentaje = AnimalProgress.instance.ObtenerPorcentaje();
        barraVida.fillAmount = porcentaje;
    }
}