using UnityEngine;
using UnityEngine.SceneManagement;

public class ComenzarRescateAnimal : MonoBehaviour
{
    public void Comenzar()
    {
        SceneManager.LoadScene("RescateAnimalEscena");
    }

    public void Regresar()
    {
        SceneManager.LoadScene("IniciioRescateAnimal");
    }

    public void Instrucciones()
    {
        SceneManager.LoadScene("InstruccionesRescateAnimal");
    }

    public void Menu()
    {
        SceneManager.LoadScene("MenuTresJuegos");
    }
}
