using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;

public class QuestionsAPIClientJuan : MonoBehaviour
{
    public static QuestionsAPIClientJuan Instance;

    public List<QuestionDataJuan> Questions { get; private set; } = new List<QuestionDataJuan>();
    public bool HasQuestions => Questions != null && Questions.Count > 0;

    private const string Url = "https://aposporic-lelah-microclimatic.ngrok-free.dev/juan/questions";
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

    public QuestionDataJuan GetRandomQuestion()
    {
        if (!HasQuestions) return null;
        return Questions[Random.Range(0, Questions.Count)];
    }

    IEnumerator FetchQuestions()
    {
        UnityWebRequest web = UnityWebRequest.Get(Url);
        web.downloadHandler = new DownloadHandlerBuffer();
        web.SetRequestHeader("ngrok-skip-browser-warning", "true");
        web.certificateHandler = new ForceAcceptAllJuan();
        yield return web.SendWebRequest();

        if (web.result != UnityWebRequest.Result.Success)
        {
            Debug.Log("[QuestionsAPIClientJuan] Error fetching questions: " + web.error + " | " + web.downloadHandler.text);
            yield break;
        }

        List<APIQuestionsJuan> apiQuestions;
        try
        {
            apiQuestions = JsonConvert.DeserializeObject<List<APIQuestionsJuan>>(web.downloadHandler.text);
        }
        catch (System.Exception e)
        {
            Debug.Log("[QuestionsAPIClientJuan] Error parsing questions JSON: " + e.Message);
            yield break;
        }

        List<QuestionDataJuan> parsed = new List<QuestionDataJuan>();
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

            parsed.Add(new QuestionDataJuan(
                q.informative_text,
                q.question_text,
                answers,
                correctIndex
            ));
        }

        Questions = parsed;
        Debug.Log("[QuestionsAPIClientJuan] Questions loaded from API: " + Questions.Count);
    }
}
