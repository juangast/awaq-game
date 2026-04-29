using System.Collections;
using UnityEngine;

public class VictoriaSceneControllerJuan : MonoBehaviour
{
    void Start()
    {
        int postulantId = PlayerPrefs.GetInt("PostulantId", 1);
        StartCoroutine(EvaluateAfterFetch(postulantId));
    }

    IEnumerator EvaluateAfterFetch(int postulantId)
    {
        if (AchievementsAPIClientJuan.Instance == null) yield break;
        yield return AchievementsAPIClientJuan.Instance.EnsureLoaded();
        yield return AchievementsAPIClientJuan.Instance.FetchUnlocked(postulantId);
        EvaluateAchievements(postulantId);
    }

    void EvaluateAchievements(int postulantId)
    {
        int runCoins = PlayerPrefs.GetInt("JuanRunCoins", 0);
        int runKeys = PlayerPrefs.GetInt("JuanRunKeys", 0);
        int runEnemiesKilled = PlayerPrefs.GetInt("JuanRunEnemiesKilled", 0);
        int runLives = PlayerPrefs.GetInt("JuanRunLives", 0);

        AchievementsAPIClientJuan.Instance.UnlockByKey(postulantId, "juan_primera_aventura");

        if (runCoins >= 10)
            AchievementsAPIClientJuan.Instance.UnlockByKey(postulantId, "juan_coleccionista");

        if (runKeys >= 3)
            AchievementsAPIClientJuan.Instance.UnlockByKey(postulantId, "juan_sabio");

        if (runEnemiesKilled >= 5)
            AchievementsAPIClientJuan.Instance.UnlockByKey(postulantId, "juan_guerrero");

        if (runLives >= 3)
            AchievementsAPIClientJuan.Instance.UnlockByKey(postulantId, "juan_intacto");
    }
}
