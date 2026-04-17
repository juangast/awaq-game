using UnityEngine;
using UnityEngine.SceneManagement;

public class menuControllerMainL : MonoBehaviour
{
    public void FugaSalvaje()
    {
        SceneManager.LoadScene("StartSceneLuis");
    }

    public void Laberinto()
    {
        SceneManager.LoadScene("EntrarJuan");
    }

    public void Agronomia(){
        SceneManager.LoadScene("MenuGabriel");
    }


    public void CombatePorEducacion()
    {
        SceneManager.LoadScene("menuAaron");
    }

    public void RescateAnimal()
    {
        SceneManager.LoadScene("IniciioRescateAnimal");
    }
}
