using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TransitionPanel : MonoBehaviour{

    [SerializeField] private CanvasRenderer panel;
    [SerializeField] public TextMeshProUGUI message;
    public string text;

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
