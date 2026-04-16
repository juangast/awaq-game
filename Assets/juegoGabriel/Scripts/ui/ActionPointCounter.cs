using TMPro;
using UnityEngine;

public class ActionPointCounter : MonoBehaviour {

    [SerializeField] private CanvasRenderer panel;
    [SerializeField] private TextMeshProUGUI count;

    public void SetCount(int points){
        count.text = $"Puntos: {points}";
    }

    public void Hide(){
        gameObject.SetActive(false);
    }

    public void Show(){
        gameObject.SetActive(true);
    }

}
