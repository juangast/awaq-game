using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class SimulationState : GameState {
    public override StateType type => StateType.Simulation;
    public SimulationState(GameManager gameManager) : base(gameManager){}
    private Action _callback;

    IEnumerator WeatherEffect(){
        
        gameManager.sfx.PlayRainSound();

        yield return new WaitForSeconds(1.5f);

        Simulate();

        gameManager.sfx.StopCurrentSound();
    }    

    private void Simulate(){

        gameManager.grid.SimulateTurn();
        gameManager.gridView.RenderGarden();

        // Check for game over condition (half or more plants dead)
        if(gameManager.CheckGameOver()){
            return; // Game over, scene will be loaded by CheckGameOver
        }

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