using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AchievementSceneController : MonoBehaviour{

    private List<Achievement> achievements;
    public IAchievementService _achievementService;

    public async void Awake(){
        
        _achievementService = new HttpAchievementService();

        achievements = await _achievementService.GetPlayerAchievements(1);
    }

    public void BackToMenu(){
        SceneManager.LoadScene("MenuGabriel");
    }

}
