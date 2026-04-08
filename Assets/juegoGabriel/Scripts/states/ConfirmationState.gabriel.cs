using UnityEngine;

public class ConfirmationState : GameState {

    public override StateType type => StateType.Confirmation;

    public ConfirmationState(GameManager gameManager) : base(gameManager){}

    public override void OnEnter(){
        Debug.Log("Entering Confirmation state");
    }

    public override void OnExit(){
        Debug.Log("Exiting Confirmation state");
    }

    public override void Update(){}

    public void OnConfirmed(){
        gameManager.grid.Commit();
        gameManager.Transition(StateType.Decision);
    }    

    public void OnCancelled(){
        gameManager.Transition(StateType.Decision);
    }

    public override void HandleEvent(Event gameEvent){
         switch(gameEvent.type){
            case EventType.Confirmed: OnConfirmed();
                break;
            case EventType.Cancelled: OnCancelled();
                break;
            default:
                break;
        }

    }

}