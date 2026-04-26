using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuestionBoxBehaviorLuis : MonoBehaviour
{
    private bool triggered = false;
    private QuestionDataLuis currentQuestion;
    private UIControllerLuis ui;

    void Update()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (transform.position.x < player.transform.position.x - 50f)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (triggered) return;
        if (!collision.gameObject.CompareTag("Player")) return;

        if (QuestionsAPIClientLuis.Instance == null || !QuestionsAPIClientLuis.Instance.HasQuestions)
        {
            Destroy(gameObject);
            return;
        }

        triggered = true;
        GameControlLuis.Instance.sfxManager.PlayQuestionBox();
        Time.timeScale = 0f;

        ui = GameControlLuis.Instance.uiController;

        var apiQuestions = QuestionsAPIClientLuis.Instance.Questions;
        currentQuestion = apiQuestions[Random.Range(0, apiQuestions.Count)];

        ShowInfoPhase();
    }

    private Color originalPanelColor;

    void ShowInfoPhase()
    {
        if (ui.hudPanel != null)
            ui.hudPanel.SetActive(false);

        if (ui.hudPanelImage != null)
        {
            originalPanelColor = ui.hudPanelImage.color;
            ui.hudPanelImage.color = new Color(originalPanelColor.r, originalPanelColor.g, originalPanelColor.b, 0f);
        }

        ui.questionPanel.SetActive(true);
        ui.infoText.text = currentQuestion.infoText;
        ui.infoText.gameObject.SetActive(true);

        ui.questionText.gameObject.SetActive(false);
        foreach (Button btn in ui.answerButtons)
        {
            btn.gameObject.SetActive(false);
        }

        ui.continueButton.gameObject.SetActive(true);
        ui.continueButton.onClick.RemoveAllListeners();
        ui.continueButton.onClick.AddListener(() =>
        {
            ShowQuestionPhase();
        });
    }

    void ShowQuestionPhase()
    {
        ui.infoText.gameObject.SetActive(false);
        ui.continueButton.gameObject.SetActive(false);

        if (ui.continueText != null)
            ui.continueText.SetActive(false);

        ui.questionText.text = currentQuestion.questionText;
        ui.questionText.gameObject.SetActive(true);

        for (int i = 0; i < 4; i++)
        {
            ui.answerButtons[i].gameObject.SetActive(true);
            ui.answerTexts[i].text = currentQuestion.answers[i];

            ui.answerButtons[i].onClick.RemoveAllListeners();
            int index = i;
            ui.answerButtons[i].onClick.AddListener(() =>
            {
                OnAnswerSelected(index);
            });
        }
    }

    void OnAnswerSelected(int selected)
    {
        GameControlLuis.Instance.sfxManager.PlayButtonPress();

        if (selected == currentQuestion.correctIndex)
        {
            GameControlLuis.Instance.sfxManager.PlayCorrectAnswer();
            GameControlLuis.Instance.AddPoints(50);
            GameControlLuis.Instance.AddRunCorrectAnswer();
            GameControlLuis.Instance.uiController.ShowGhostPoints(50);
        }
        else
        {
            GameControlLuis.Instance.sfxManager.PlayWrongAnswer();
        }

        ui.questionPanel.SetActive(false);
        if (ui.hudPanel != null)
            ui.hudPanel.SetActive(true);
        if (ui.hudPanelImage != null)
            ui.hudPanelImage.color = originalPanelColor;
        if (ui.continueText != null)
            ui.continueText.SetActive(true);
        Time.timeScale = 1f;
        Destroy(gameObject);
    }
}
