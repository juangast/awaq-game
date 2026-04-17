using System;
using System.Collections;
using UnityEngine;

public class InitialState : GameState {
    public override StateType type => StateType.Initial;
    public InitialState(GameManager gameManager) : base(gameManager){

    }

    public override void OnEnter(Action callback = null){
        Debug.Log("Entering Initial state");
        gameManager.informationPanel.Show();
    }

    public override void OnExit(){
        Debug.Log("Exiting Initial state");
    }

    public override void HandleEvent(Event gameEvent){
        switch(gameEvent.type){
            case EventType.Confirmed:
                OnNextClicked();
                break;
            case EventType.Cancelled:
                OnSkipClicked();
                break;
            default:
                break;
        }
    }

    private void OnNextClicked(){
        if (gameManager.informationPanel.IsLastImage()){
            OnSkipClicked();
        }
        else{
            Debug.Log("Advance to next");
            gameManager.informationPanel.AdvanceToNext();
        }
    }            

    private void OnSkipClicked(){
        gameManager.informationPanel.Hide();
        gameManager.NextRound();
    }
}