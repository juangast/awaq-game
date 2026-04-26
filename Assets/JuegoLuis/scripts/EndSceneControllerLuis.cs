using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndSceneControllerLuis : MonoBehaviour
{
    public TextMeshProUGUI pointsText;

    void Start()
    {
        int basePoints = PlayerPrefs.GetInt("Points");
        float multiplier = PlayerPrefs.GetFloat("ScoreMultiplier", 1f);
        string difficultyName = PlayerPrefs.GetString("DifficultyName", "Facil");
        int total = Mathf.RoundToInt(basePoints * multiplier);

        pointsText.text = "Puntos: " + basePoints + " x " + multiplier + " (" + difficultyName + ") = " + total;

        int postulantId = PlayerPrefs.GetInt("PostulantId", 1);
        CoinsAPIClientLuis.Instance.SendCoins(postulantId, total);

        StartCoroutine(EvaluateAfterFetch(postulantId, total, difficultyName));
    }

    IEnumerator EvaluateAfterFetch(int postulantId, int total, string difficultyName)
    {
        if (AchievementsAPIClientLuis.Instance == null) yield break;
        yield return AchievementsAPIClientLuis.Instance.FetchUnlocked(postulantId);
        EvaluateAchievements(postulantId, total, difficultyName);
    }

    void EvaluateAchievements(int postulantId, int totalPoints, string difficultyName)
    {
        int runCoins = PlayerPrefs.GetInt("RunCoins", 0);
        int runCorrect = PlayerPrefs.GetInt("RunCorrectAnswers", 0);
        int runTimeSeconds = PlayerPrefs.GetInt("RunTimeSeconds", 0);

        AchievementsAPIClientLuis.Instance.UnlockByKey(postulantId, "luis_primer_escape");

        if (runCoins >= 20)
            AchievementsAPIClientLuis.Instance.UnlockByKey(postulantId, "luis_coleccionista");

        if (runCorrect >= 5)
            AchievementsAPIClientLuis.Instance.UnlockByKey(postulantId, "luis_sabio");

        if (runTimeSeconds >= 60 && difficultyName == "Dificil")
            AchievementsAPIClientLuis.Instance.UnlockByKey(postulantId, "luis_superviviente");

        if (totalPoints >= 1000 && difficultyName == "Dificil")
            AchievementsAPIClientLuis.Instance.UnlockByKey(postulantId, "luis_veloz");
    }

    public void RestartGame()
    {
        SFXManagerLuis.Instance.PlayButtonPress();
        SceneManager.LoadScene("DifficultySceneLuis");
    }

    public void LeaveGame()
    {
        SFXManagerLuis.Instance.PlayButtonPress();
        SceneManager.LoadScene("MenuTresJuegos");
        //Application.Quit();
    }
}
