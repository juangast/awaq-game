using System;
using UnityEngine;

public class HealActionState : GameState {

    public override StateType type => StateType.Heal;

    public HealActionState(GameManager gameManager) : base(gameManager){}
    public override void Update(){
        gameManager.pointCounter.SetCount(gameManager.actionPoints);

        if(gameManager.actionPoints < 2) gameManager.NextRound();
    }

    public override void OnEnter(Action callback = null){
        Debug.Log("Entering heal state");
        gameManager.gridView.VisualizeGarden();
        gameManager.toolPanel.MarkHeal();
        gameManager.sfx.PlayHealSound();

        if(callback != null) callback();
    }

    public override void OnExit(){}

    private void OnCellHovered(CellHoveredEvent cellEvent){
                   
            int x = cellEvent.cellPosition.x;
            int y = cellEvent.cellPosition.y;

            gameManager.grid.SetSelectedCell(x, y);        
            gameManager.gridView.RenderGarden();
    }

    private void OnCellClicked(CellClickedEvent cellEvent){
        
        if(gameManager.actionPoints < 2) return;

        int x = cellEvent.cellCoords.x;
        int y = cellEvent.cellCoords.y;

        var cell = gameManager.grid.GetCell(x, y);

        if (cell == null || !cell.HasPlant() || cell.plant.health <= 0){
            Debug.Log("Heal tool requires a live plant cell.");
            return;
        }

        int healPower = 2;
        int currentHealth = cell.plant.health;
        int healedHealth = Math.Min(10, currentHealth + healPower);

        gameManager.confirmationPanel.Show($"Puntos de accion: -2\nCurar planta: {currentHealth} → {healedHealth}");

        int selectedX = x;
        int selectedY = y;
        int points = gameManager.actionPoints;

        gameManager.Transition(StateType.Confirmation, () => {
            gameManager.grid.GetCell(selectedX, selectedY).plant.Heal(healPower);
            gameManager.actionPoints = points - 2;
            gameManager.sfx.PlayHealSound();
        });
    }

    public override void HandleEvent(Event gameEvent){
           
        switch(gameEvent.type){
            case EventType.CellHovered: OnCellHovered((CellHoveredEvent)gameEvent);
                break;
            case EventType.CellClicked: OnCellClicked((CellClickedEvent)gameEvent);
                break;
            case EventType.HealClicked:
                gameManager.toolPanel.ResetButtonColors();
                gameManager.Transition(StateType.Decision);
                break;
            case EventType.WaterClicked: 
            case EventType.NutrientClicked: 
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