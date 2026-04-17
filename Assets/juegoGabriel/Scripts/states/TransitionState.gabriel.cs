using System;
using System.Collections;
using UnityEngine;

public class TransitionState : GameState {
    public override StateType type => StateType.Transition;
    public TransitionPanel panel;
    private Action _callback;

    public TransitionState(GameManager gameManager) : base(gameManager){
        panel = gameManager.transitionPanel;
    }

    IEnumerator WriteSentence(){
      
        Debug.Log(panel);

        yield return new WaitForSeconds(0.2f);
        foreach(char c in panel.text){
            panel.message.text += c;
            yield return new WaitForSeconds(0.05f);
        }

        yield return new WaitForSeconds(0.5f);

        if(_callback != null)  _callback();
    }    

    public override void OnEnter(Action callback = null){
        Debug.Log("Entering Transition state");
        
        _callback = callback;

        panel.message.text = "";
        panel.Show();
        gameManager.StartCoroutine(WriteSentence());
    }

    public override void OnExit(){
        Debug.Log("Exiting Transition state");
        panel.Hide();
        panel.message.text = "";
    }

    public override void Update(){}

    public override void HandleEvent(Event gameEvent){}
}