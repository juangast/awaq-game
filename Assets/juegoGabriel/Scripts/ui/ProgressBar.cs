using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ProgressBar : MonoBehaviour{

    [SerializeField] private Scrollbar roundScrollBar; 
    [SerializeField] private TextMeshProUGUI roundText;

    public void SetRound(int round){

        int total = PlayerPrefs.GetInt("RoundLimit");
        float percentage = (float)round / total;

        roundText.text = $"Ronda: {round}/{total}";
        roundScrollBar.size = percentage;
    }   

    public void Hide(){
        gameObject.SetActive(false);
    }

    public void Show(){
        gameObject.SetActive(true);
    }
}
