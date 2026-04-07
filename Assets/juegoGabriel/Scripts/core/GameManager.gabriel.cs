using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Main controller of the game. It holds the main model (Grid) and manages the current game state.
/// </summary>
public class GameManager : MonoBehaviour{

    // Hardcoded values
    private const int GRID_WIDTH  = 11;
    private const int GRID_HEIGHT = 11;

    // UI elements

    [SerializeField] private ToolPanel toolPanel;
    [SerializeField] private GridView gridView;

    // Game State

    public Grid grid { get; private set; }
    private Dictionary<StateType, GameState> states;
    private GameState currentState;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){

        grid = new Grid(GRID_WIDTH,GRID_HEIGHT);

        states = new Dictionary<StateType, GameState>();

        // TODO : Implement each individual state

        // states[StateType.PlayerTurn] = new PlayerTurnState(this);
        // states[StateType.Simulation] = new SimulationState(this);
        // states[StateType.GameOver]   = new GameOverState(this);
    }

    /// <summary>
    /// Dispatches a game event to the current state.
    /// States are responsible for handling events and performing state transitions when necessary.
    /// </summary>
    /// <param name="gameEvent">
    /// Encapsulates information about a user interaction or game occurrence.
    /// </param>
    public void Dispatch(Event gameEvent){

        // TODO: Extract event handling logic to individual states. This is just a temporary implementation.

        switch(gameEvent.type){
            case EventType.CellHovered:
                CellHoveredEvent cellHoveredEvent = (CellHoveredEvent)gameEvent;
                Debug.Log($"Cell hovered at position: {cellHoveredEvent.cellPosition}");
                break;
            case EventType.CellClicked:
                CellClickedEvent cellClickedEvent = (CellClickedEvent)gameEvent;
                Debug.Log($"Cell clicked at position: {cellClickedEvent.cellCoords}");
                break;
            case EventType.WaterClicked:
                Debug.Log("Water tool selected");
                gridView.VisualizeWaterLevels();
                break;
            case EventType.NutrientClicked:
                Debug.Log("Nutrient tool selected");
                gridView.VisualizeNutrientLevels();
                break;
            case EventType.HealClicked:
                Debug.Log("Heal tool selected");
                break;
            default:
                Debug.LogWarning($"Unhandled event type: {gameEvent.type}");
                break;
        }

        if(currentState == null) return;

        currentState.HandleEvent(gameEvent);
    }

    /// <summary>
    /// Transitions the game to a new state. 
    /// The current state is exited and the new state is entered.
    /// </summary>
    /// <param name="newState">
    /// The type of the new state to transition to.
    /// </param>
    /// <returns>
    /// True if the transition was successful, false otherwise.
    /// </returns>
    public bool Transition(StateType newState){
        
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
