using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverController_gabriel : MonoBehaviour {
    [SerializeField] private TextMeshProUGUI titleText;    
    [SerializeField] private TextMeshProUGUI statsText;

    void Start(){
        DisplayResults();
    }

    private void DisplayResults(){
        int gameResult = PlayerPrefs.GetInt("GameResult", 0);
        int alivePlants = PlayerPrefs.GetInt("AlivePlants", 0);
        int totalPlants = PlayerPrefs.GetInt("TotalPlants", 0);
        int finalRound = PlayerPrefs.GetInt("FinalRound", 0);


        if (gameResult == 1){
            ShowVictory(alivePlants, totalPlants, finalRound);
        }
        else{
            ShowDefeat(alivePlants, totalPlants, finalRound);
        }
    }

 
    private void ShowVictory(int alive, int total, int round)
    {
        if (titleText != null){ 
            titleText.text = "¡VICTORIA!";
        }
        if (statsText != null){
            statsText.text = $"Rondas completadas: {round}\n" +
                           $"Plantas vivas: {alive}/{total}\n";
        }
    }
 
    private void ShowDefeat(int alive, int total, int round){
        if (titleText != null){
            titleText.text = "DERROTA";
        }
        if (statsText != null){
            statsText.text = 
                $"Rondas alcanzadas: {round}\n" + 
                $"Plantas vivas: {alive}/{total}\n";
        }
    }

    public void RestartGame(){
        SceneManager.LoadScene("GameGabriel");
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MenuGabriel");
    }
}
