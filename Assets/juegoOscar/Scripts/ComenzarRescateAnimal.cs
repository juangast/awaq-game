using UnityEngine;
using UnityEngine.SceneManagement;

public class ComenzarRescateAnimal : MonoBehaviour
{
    public void Comenzar()
    {
        SceneManager.LoadScene("RescateAnimalEscena");
    }
}
