using TMPro;
using UnityEngine;

public class ConfirmationPanel : MonoBehaviour{
    

    [SerializeField] private TextMeshProUGUI messageText;
    private GameManager gameManager;

    public void Start(){
        gameManager = FindFirstObjectByType<GameManager>();
        Hide();
    }

    public void OnConfirmButtonClicked(){        
        ConfirmedEvent confirmedEvent = new ConfirmedEvent();
        gameManager.Dispatch(confirmedEvent);
        Hide();
    }

    public void OnBackButtonClicked(){        
        CancelledEvent cancelledEvent = new CancelledEvent();
        gameManager.Dispatch(cancelledEvent);
        Hide();
    }

    public void Hide(){
        gameObject.SetActive(false);
    }

    public void Show(string message){

        messageText.text = message;

        gameObject.SetActive(true);
    }
}
