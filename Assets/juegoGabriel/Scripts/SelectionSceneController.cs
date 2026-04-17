using UnityEngine;
using UnityEngine.SceneManagement;

public class SelectModeSceneController : MonoBehaviour{

    public void ChooseFive(){
        PlayerPrefs.SetInt("RoundLimit", 5);
        GoToGameGabriel();
    }

    public void ChooseTen(){
        PlayerPrefs.SetInt("RoundLimit", 10);
        GoToGameGabriel();
    }


    public void ChooseFiften(){
        PlayerPrefs.SetInt("RoundLimit", 15);
        GoToGameGabriel();
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MenuGabriel");
    }

    private void GoToGameGabriel(){
        SceneManager.LoadScene("GameGabriel");
    }
}
