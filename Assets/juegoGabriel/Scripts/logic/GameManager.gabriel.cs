using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour{

    // Hardcoded values
    private const int GRID_WIDTH  = 11;
    private const int GRID_HEIGHT = 11;

    private Grid grid;
    private Dictionary<GameStates, GameState> states;
    private GameState currentState;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){

        grid = new Grid(GRID_WIDTH,GRID_HEIGHT);

        states = new Dictionary<GameStates, GameState>();

        // TODO : Implement each individual state
        // states[GameStates.PlayerTurn] = new PlayerTurnState(this);
        // states[GameStates.Simulation] = new SimulationState(this);
        // states[GameStates.GameOver]   = new GameOverState(this);
    }

    public Grid GetGrid(){
        return grid;
    }

    public void Dispatch(Events eventType, object data){
        currentState.HandleEvent(eventType, data);
    }
    public bool Transition(GameStates newState){
        
        if(!states.ContainsKey(newState)) return false;
        
            currentState.OnExit();
            currentState = states[newState];
            currentState.OnEnter();

            return true;
        }

    // Update is called once per frame
    void Update(){

        if(currentState == null) return;

        currentState.Update();
    }
}
