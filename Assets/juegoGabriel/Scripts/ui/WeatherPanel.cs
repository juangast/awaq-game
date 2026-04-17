using TMPro;
using UnityEngine;

public class WeatherPanel : MonoBehaviour{
    
    [SerializeField] private CanvasRenderer panel;
    [SerializeField] private CanvasRenderer[] effectShards;
    [SerializeField] private TextMeshProUGUI message;

    void Start(){
        Hide();
    }

    public void Hide(){
        panel.gameObject.SetActive(false);
    }

    public void Show(){
        panel.gameObject.SetActive(true);
    }
}
