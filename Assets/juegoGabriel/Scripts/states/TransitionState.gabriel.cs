using System;
using UnityEngine;

public class TransitionState : GameState {
    public override StateType type => StateType.Transition;
    public TransitionPanel panel;

    public TransitionState(GameManager gameManager) : base(gameManager){
        panel = gameManager.transitionPanel;
    }

    public override void OnEnter(Action callback = null){
        Debug.Log("Entering Transition state");
        int round = gameManager.round;
        panel.text = $"Ronda {round}";
        panel.Show();
    }

    public override void OnExit(){
        Debug.Log("Exiting Transition state");
        panel.Hide();
    }

    public override void Update(){}

    public override void HandleEvent(Event gameEvent){}
}