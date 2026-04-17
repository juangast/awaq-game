using System;
using UnityEngine;

public class NutrientActionState : GameState {

    public override StateType type => StateType.Nutrient;

    public NutrientActionState(GameManager gameManager) : base(gameManager){}
    public override void Update(){
        gameManager.pointCounter.SetCount(gameManager.actionPoints);

        if(gameManager.actionPoints < 2) gameManager.NextRound();
    }

    public override void OnEnter(Action callback = null){
        Debug.Log("Entering nutrient state");
        gameManager.gridView.VisualizeNutrientLevels();
        gameManager.toolPanel.MarkNutrient();
        gameManager.sfx.PlayNutrientSound();

        if(callback != null) callback();
    }

    public override void OnExit(){}

    private void OnCellHovered(CellHoveredEvent cellEvent){
                   
            int x = cellEvent.cellPosition.x;
            int y = cellEvent.cellPosition.y;

            gameManager.grid.SetSelectedCell(x, y);
            gameManager.grid.SetNutrientInput(10);
        
            gameManager.grid.Preview();
            gameManager.gridView.RenderGarden();
    }

    private void OnCellClicked(CellClickedEvent cellEvent){
        
        if(gameManager.actionPoints < 2) return;

        int x = cellEvent.cellCoords.x;
        int y = cellEvent.cellCoords.y;

        gameManager.grid.SetSelectedCell(x, y);

        int deltaWater = gameManager.grid.waterFlowDelta[x,y];
        int deltaNutrient = gameManager.grid.nutrientFlowDelta[x,y];

        gameManager.confirmationPanel.Show($"Puntos de accion: -2\nAgua: {deltaWater}\nNutrientes: {deltaNutrient}");

        gameManager.Transition(StateType.Confirmation, () => {
            gameManager.actionPoints -= 2;
            gameManager.grid.Commit();
            gameManager.sfx.PlayNutrientSound();
        });
    }

    public override void HandleEvent(Event gameEvent){
           
        switch(gameEvent.type){
            case EventType.CellHovered: OnCellHovered((CellHoveredEvent)gameEvent);
                break;
            case EventType.CellClicked: OnCellClicked((CellClickedEvent)gameEvent);
                break;
            case EventType.NutrientClicked: 
                gameManager.toolPanel.ResetButtonColors();
                gameManager.Transition(StateType.Decision);
                break;
            case EventType.WaterClicked: 
            case EventType.HealClicked:
            case EventType.RequestedMenu:
            case EventType.TransplantClicked:
                // Re-dispatch to decision state
                gameManager.Transition(StateType.Decision, () => { gameManager.Dispatch(gameEvent); });
                break;
            default:
                break;
        }
    }
}