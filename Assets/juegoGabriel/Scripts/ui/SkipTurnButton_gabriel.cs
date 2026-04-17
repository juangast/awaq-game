using UnityEngine;

public class SkipTurnButton_gabriel : MonoBehaviour{

    private GameManager gameManager;

    public void Start(){
        gameManager = FindFirstObjectByType<GameManager>();
    }

    public void OnClicked(){
        RequestedSkipTurnEvent skipTurnEvent = new RequestedSkipTurnEvent();
        gameManager.Dispatch(skipTurnEvent);
    }
}
