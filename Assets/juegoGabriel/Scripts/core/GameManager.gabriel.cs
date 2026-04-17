using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Main controller of the game. It holds the main model (Grid) and manages the current game state.
/// </summary>
public class GameManager : MonoBehaviour{

    // Hardcoded values
    private const int GRID_WIDTH  = 11;
    private const int GRID_HEIGHT = 11;


    // UI elements

    [SerializeField] public ToolPanel toolPanel;
    [SerializeField] public GridView gridView;
    [SerializeField] public TransitionPanel transitionPanel;
    [SerializeField] public ConfirmationPanel confirmationPanel;
    [SerializeField] public ProgressBar progress;
    [SerializeField] public ActionPointCounter pointCounter;
    [SerializeField] public WeatherPanel weatherPanel;
    [SerializeField] public SFXManager_gabriel sfx;
    [SerializeField] public InformationPanel_gabriel informationPanel;
    // Game State

    public Grid grid { get; private set; }
    private Dictionary<StateType, GameState> states;
    private GameState currentState;
    private StateType prev;
    public int actionPoints { get; set; }
    public int round {get; private set;}

    /// <summary>
    /// Dispatches a game event to the current state.
    /// States are responsible for handling events and performing state transitions when necessary.
    /// </summary>
    /// <param name="gameEvent">
    /// Encapsulates information about a user interaction or game occurrence.
    /// </param>
    public void Dispatch(Event gameEvent){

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
    public bool Transition(StateType newState, Action callback = null){
        
        if(!states.ContainsKey(newState)) return false;
        
        prev = currentState.type;

        currentState.OnExit();
        currentState = states[newState];
        currentState.OnEnter(callback);
        return true;
    }
    
    public void BackToPrev(Action callback = null){
        Transition(prev, callback);
    }

    public bool NextRound(){

        int totalRounds = PlayerPrefs.GetInt("RoundLimit");

        actionPoints = 15;

        if(round >= totalRounds){
            CheckFinalResult();
            return false;
        }

        transitionPanel.text = $"Ronda {++round}";

        return
            Transition(StateType.Transition, () => {
                Transition(StateType.Simulation, () => {

                    transitionPanel.text = "¡Tu turno!";

                    Transition(StateType.Transition, () => {
                        Transition(StateType.Decision);
                    });
                });
            });
    }

    public void BackToMenu(){
        SceneManager.LoadScene("MenuGabriel");
    }

    /// <summary>
    /// Checks if the game should end based on plant survival.
    /// Returns true if game over conditions are met.
    /// </summary>
    public bool CheckGameOver(){
        int totalPlants = grid.CountTotalPlants();
        int alivePlants = grid.CountAlivePlants();
        int deadPlants = grid.CountDeadPlants();

        if (totalPlants > 0 && deadPlants >= totalPlants / 2.0f){
            PlayerPrefs.SetInt("GameResult", 0); // 0 = defeat
            PlayerPrefs.SetInt("AlivePlants", alivePlants);
            PlayerPrefs.SetInt("TotalPlants", totalPlants);
            PlayerPrefs.SetInt("FinalRound", round);
            PlayerPrefs.Save();

            SceneManager.LoadScene("GameOverGabriel");
            return true;
        }

        return false;
    }

    /// <summary>
    /// Checks victory/defeat conditions at the end of all rounds.
    /// </summary>
    public void CheckFinalResult(){
        int totalPlants = grid.CountTotalPlants();
        int alivePlants = grid.CountAlivePlants();

        if (totalPlants > 0 && alivePlants < totalPlants / 2.0f){
            PlayerPrefs.SetInt("GameResult", 0);
        } else {
            PlayerPrefs.SetInt("GameResult", 1);
        }

        PlayerPrefs.SetInt("AlivePlants", alivePlants);
        PlayerPrefs.SetInt("TotalPlants", totalPlants);
        PlayerPrefs.SetInt("FinalRound", round);
        PlayerPrefs.Save();

        SceneManager.LoadScene("GameOverGabriel");
    }

    // Update is called once per frame
    void Update(){

        progress.SetRound(round);

        if(currentState == null) return;

        currentState.Update();
    }

      // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){

        round = 0;
        grid = new Grid(GRID_WIDTH,GRID_HEIGHT);

        states = new Dictionary<StateType, GameState>();

        states[StateType.Decision]     = new DecisionState(this);
        states[StateType.Confirmation] = new ConfirmationState(this);
        states[StateType.Transition]   = new TransitionState(this);
        states[StateType.Initial]      = new InitialState(this);
        states[StateType.Simulation]   = new SimulationState(this);
        states[StateType.Water]        = new WaterActionState(this);
        states[StateType.Nutrient]     = new NutrientActionState(this);
        states[StateType.Heal]         = new HealActionState(this);
        states[StateType.Transplant]   = new TransplantActionState(this);


        currentState = states[StateType.Initial];
        prev = currentState.type;
        currentState.OnEnter();
    }

}
