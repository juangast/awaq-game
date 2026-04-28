using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AchievementSceneController : MonoBehaviour{

    [SerializeField] private AchievementCardPanel[] cards;
    [SerializeField] private TextMeshProUGUI pageCounter;
    [SerializeField] private CanvasRenderer prevButton;
    [SerializeField] private CanvasRenderer nextButton;
    [SerializeField] private TextMeshProUGUI noAchievementsLabel;

    private int page = 1;
    private int totalPages = 1;
    private List<Achievement> achievements;
    public IAchievementService _achievementService;

    public async void Awake(){
        
        _achievementService = new HttpAchievementService();

        achievements = await _achievementService.GetPlayerAchievements(1);
    
        totalPages = (int)Math.Ceiling((float)achievements.Count / 3);

        DisplayCurrentPage();
    }

    public void Update(){
        pageCounter.text = $"{page} / {totalPages}";

        prevButton.gameObject.SetActive(page > 1);
        nextButton.gameObject.SetActive(page < totalPages);
    }

    public async Task LoadImageForCard(string image_url, AchievementCardPanel card){
        Sprite sprite = await _achievementService.DownloadImage(image_url);
        
        if(card != null){
            card.achievementImage.sprite = sprite;
        }
    }

    public void DisplayCurrentPage(){
        
        noAchievementsLabel.gameObject.SetActive(false);

        int perPage = 3;
        int offset = perPage * (page - 1);
        int n = achievements.Count;

        if(n == 0){
            noAchievementsLabel.gameObject.SetActive(true);
            noAchievementsLabel.text = "No has desbloqueado ningún logro aún.";
        }

        for(int i = 0; i < perPage; i++){
            AchievementCardPanel card = cards[i];
            
            if(offset + i >= n){
                card.gameObject.SetActive(false);
                continue;
            }

            Achievement achieved = achievements[offset + i];
            card.title.text = achieved.Name;
            card.description.text = achieved.Description;
            card.gameObject.SetActive(true);
            
            // Load the achievement image asynchronously
            LoadImageForCard(achieved.Image_Url, card);
        }
    }

    public void NextPage(){
        page = Math.Min(page + 1, totalPages);   
        DisplayCurrentPage();
    }

    public void PrevPage(){
        page = Math.Max(page - 1, 1);   
        DisplayCurrentPage();
    }

    public void BackToMenu(){
        SceneManager.LoadScene("MenuGabriel");
    }

}
