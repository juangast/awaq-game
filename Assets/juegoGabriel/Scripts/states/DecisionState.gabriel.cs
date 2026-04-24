using System;
using Unity.VisualScripting;
using UnityEngine;

public class DecisionState : GameState {

    public override StateType type => StateType.Decision;

    public DecisionState(GameManager gameManager) : base(gameManager){}

    public override void OnEnter(Action callback = null){

        Debug.Log("Entering decision state");

        gameManager.pointCounter.Show();
        gameManager.toolPanel.Show();
        gameManager.progress.Show();

        gameManager.toolPanel.ResetButtonColors();
        gameManager.gridView.VisualizeGarden();

        if(callback != null) callback();
    }

    public override void OnExit(){
        Debug.Log("Exiting decision state");
    }

    public override void Update(){
        gameManager.pointCounter.SetCount(gameManager.actionPoints);

        if(gameManager.actionPoints < 2) gameManager.NextRound();
    }

    private void OnCellHovered(CellHoveredEvent cellEvent){
       
            
        int x = cellEvent.cellPosition.x;
        int y = cellEvent.cellPosition.y;

        Debug.Log($"Cell hovered at ({x}, {y})");

        gameManager.grid.SetSelectedCell(x, y);
    }

    private void OnCellClicked(CellClickedEvent cellEvent){
        
        if(gameManager.actionPoints < 2) return;

        int x = cellEvent.cellCoords.x;
        int y = cellEvent.cellCoords.y;

        // gameManager.grid.SetSelectedCell(x, y);
    }
    private void OnRequestedMenu(){

        gameManager.confirmationPanel.Show($"Se perderá el progreso actual. Presiona 'Confirmar' para volver al menú.");

        gameManager.Transition(StateType.Confirmation, () => {
            gameManager.BackToMenu();
        });
    }

    private void OnRequestedSkipTurn(){

        gameManager.confirmationPanel.Show($"¿Estás seguro de que deseas saltar el turno? Se avanzará a la siguiente ronda.");

        gameManager.Transition(StateType.Confirmation, () => {
            gameManager.NextRound();
        });
    }

    public override void HandleEvent(Event gameEvent){

        Debug.Log("Received event");
        Debug.Log(gameEvent);

        switch(gameEvent.type){
            case EventType.CellHovered:
                OnCellHovered((CellHoveredEvent)gameEvent);
                break;
            case EventType.CellClicked:
                OnCellClicked((CellClickedEvent)gameEvent);
                break;
            case EventType.WaterClicked:
                gameManager.Transition(StateType.Water);
                break;
            case EventType.NutrientClicked:
                gameManager.Transition(StateType.Nutrient);
                break;
            case EventType.HealClicked:
                gameManager.Transition(StateType.Heal);
                break;
            case EventType.TransplantClicked:
                gameManager.Transition(StateType.Transplant);
                break;
            case EventType.RequestedMenu:
                OnRequestedMenu();
                break;
            case EventType.RequestedSkipTurn:
                OnRequestedSkipTurn();
                break;
            default:
                break;
        }

    }

}