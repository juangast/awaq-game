using System;
using UnityEngine;

public class ConfirmationState : GameState {

    public override StateType type => StateType.Confirmation;
    public Action _callback;

    public ConfirmationState(GameManager gameManager) : base(gameManager){}

    public override void OnEnter(Action callback = null){
        Debug.Log("Entering Confirmation state");
        _callback = callback;
    }

    public override void OnExit(){
        Debug.Log("Exiting Confirmation state");
    }

    public override void Update(){}

    public void OnConfirmed(){
        if(_callback != null) _callback();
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