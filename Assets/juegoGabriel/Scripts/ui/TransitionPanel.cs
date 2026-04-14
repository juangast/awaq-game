using UnityEngine;
using UnityEngine.UI;

public class TransitionPanel : MonoBehaviour{

    [SerializeField] private CanvasRenderer panel;
    public string text;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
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
