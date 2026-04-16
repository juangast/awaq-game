using UnityEngine;
using UnityEngine.SceneManagement;

public class GameControllerRescateAnimal : MonoBehaviour
{
    [SerializeField] private string mainSceneName = "RescateAnimalEscena";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void GoToMainScene()
    {
        SceneManager.LoadScene(mainSceneName);
    }
}
