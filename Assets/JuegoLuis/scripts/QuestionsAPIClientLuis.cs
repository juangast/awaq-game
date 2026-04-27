using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;

public class QuestionsAPIClientLuis : MonoBehaviour
{
    public static QuestionsAPIClientLuis Instance;

    public List<QuestionDataLuis> Questions { get; private set; } = new List<QuestionDataLuis>();
    public bool HasQuestions => Questions != null && Questions.Count > 0;

    private const int GameId = 1;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(this.gameObject);
        StartCoroutine(FetchQuestions());
    }

    IEnumerator FetchQuestions()
    {
<<<<<<< Updated upstream
        string url = "https://127.0.0.1:2367/questions";
=======
        string url = "https://10.14.255.45:5000/questions";
>>>>>>> Stashed changes

        UnityWebRequest web = UnityWebRequest.Get(url);
        web.downloadHandler = new DownloadHandlerBuffer();
        web.certificateHandler = new ForceAcceptAllLuis();
        yield return web.SendWebRequest();

        if (web.result != UnityWebRequest.Result.Success)
        {
            UnityEngine.Debug.Log("Error fetching questions: " + web.error + " | " + web.downloadHandler.text);
            yield break;
        }

        List<APIQuestionsLuis> apiQuestions;
        try
        {
            apiQuestions = JsonConvert.DeserializeObject<List<APIQuestionsLuis>>(web.downloadHandler.text);
        }
        catch (System.Exception e)
        {
            UnityEngine.Debug.Log("Error parsing questions JSON: " + e.Message);
            yield break;
        }

        List<QuestionDataLuis> parsed = new List<QuestionDataLuis>();
        foreach (var q in apiQuestions)
        {
            if (q.game_id != GameId) continue;
            if (q.options == null || q.options.Count < 4) continue;

            string[] answers = new string[4];
            int correctIndex = 0;
            for (int i = 0; i < 4; i++)
            {
                answers[i] = q.options[i].option_text;
                if (q.options[i].is_correct) correctIndex = i;
            }

            parsed.Add(new QuestionDataLuis(
                q.informative_text,
                q.question_text,
                answers,
                correctIndex
            ));
        }

        Questions = parsed;
        UnityEngine.Debug.Log("Questions loaded from API: " + Questions.Count);
    }
}

