using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class SimulationState : GameState {
    public override StateType type => StateType.Simulation;
    public SimulationState(GameManager gameManager) : base(gameManager){}
    private Action _callback;

    IEnumerator WeatherEffect(){
      
        yield return new WaitForSeconds(3);

        Simulate();
    }    

    private void Simulate(){

        gameManager.grid.SimulateTurn();
        gameManager.gridView.RenderGarden();

        if(_callback != null) _callback(); 
    }

    public override void OnEnter(Action callback = null){
        
        Debug.Log("Entering Simulation state");

        gameManager.gridView.VisualizeGarden();
        gameManager.weatherPanel.Show();

        _callback = callback;

        gameManager.StartCoroutine(WeatherEffect());
    }

    public override void OnExit(){
        
        Debug.Log("Exiting Simulation state");

        gameManager.weatherPanel.Hide();

    }
}