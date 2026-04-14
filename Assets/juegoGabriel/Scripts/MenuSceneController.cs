using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour{

    public void GoToSelection(){
        SceneManager.LoadScene("SelectMode");
    }

    public void GoToAchievements(){
        SceneManager.LoadScene("AchievementsGabriel");
    }

    public void BackToMain(){
        SceneManager.LoadScene("MenuTresJuegos");
    }
}
