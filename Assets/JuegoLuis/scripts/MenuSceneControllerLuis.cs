using UnityEngine;
using UnityEngine.SceneManagement;


public class MenuSceneControllerLuis : MonoBehaviour
{
    public void StartGame()
    {
        SFXManagerLuis.Instance.PlayButtonPress();
        SceneManager.LoadScene("DifficultySceneLuis");
        
    }

    public void End()
    {
        SFXManagerLuis.Instance.PlayButtonPress();
        SceneManager.LoadScene("MenuTresJuegos");
        //Application.Quit();
    }
}
