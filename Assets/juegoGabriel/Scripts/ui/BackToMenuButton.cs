using UnityEngine;

public class BackToMenuButton : MonoBehaviour{
 
    private GameManager gameManager;

    public void Start(){
        gameManager = FindFirstObjectByType<GameManager>();
    }

    public void OnClicked(){
        RequestedMenuEvent menuEvent = new RequestedMenuEvent();
        gameManager.Dispatch(menuEvent);
    }
}
