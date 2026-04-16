using System;
using Unity.VisualScripting;
using UnityEngine;

public class DecisionState : GameState {

    private int actionPoints;

    private enum SelectedTool{
        None,
        Water,
        Nutrient,
        Heal
    }

    private SelectedTool selectedTool = SelectedTool.None;

    public override StateType type => StateType.Decision;

    public DecisionState(GameManager gameManager) : base(gameManager){}

    public override void OnEnter(Action callback = null){

        Debug.Log("Entering decision state");

        actionPoints = 15;

        gameManager.pointCounter.Show();
        gameManager.toolPanel.Show();
        gameManager.progress.Show();

        if(callback != null) callback();
    }

    public override void OnExit(){
        Debug.Log("Exiting decision state");
    }

    public override void Update(){
        gameManager.pointCounter.SetCount(actionPoints);

        if(actionPoints < 2) gameManager.NextRound();
    }

    private void OnCellHovered(CellHoveredEvent cellEvent){
       
          if (selectedTool == SelectedTool.None) return;
            
            int x = cellEvent.cellPosition.x;
            int y = cellEvent.cellPosition.y;

            Debug.Log($"Cell hovered at ({x}, {y})");

            gameManager.grid.SetSelectedCell(x, y);

            if(selectedTool == SelectedTool.Water){
                gameManager.grid.SetWaterInput(10);
            } else if (selectedTool == SelectedTool.Nutrient){
                gameManager.grid.SetNutrientInput(10);
            }

            gameManager.grid.Preview();
            gameManager.gridView.RenderGarden();
    }

    private void OnCellClicked(CellClickedEvent cellEvent){
        
        if(selectedTool == SelectedTool.None) return;

        if(actionPoints < 2) return;

        int x = cellEvent.cellCoords.x;
        int y = cellEvent.cellCoords.y;

        int deltaWater = gameManager.grid.waterFlowDelta[x,y];
        int deltaNutrient = gameManager.grid.nutrientFlowDelta[x,y];

        gameManager.confirmationPanel.Show($"Puntos de accion: -2\nAgua: {deltaWater}\nNutrientes: {deltaNutrient}");
    
        int points = actionPoints;

        gameManager.Transition(StateType.Confirmation, () => {
            actionPoints = points - 2;
            gameManager.grid.Commit();
        });
    }

    private void OnWaterClicked(WaterClickedEvent waterClickedEvent){
        
        if(selectedTool == SelectedTool.Water){
            selectedTool = SelectedTool.None;
            gameManager.gridView.VisualizeGarden();
            gameManager.toolPanel.ResetButtonColors();
            return;
        }

        selectedTool = SelectedTool.Water;
        gameManager.gridView.VisualizeWaterLevels();
    }

    private void OnNutrientClicked(NutrientClickedEvent nutrientClickedEvent){
        
        if(selectedTool == SelectedTool.Nutrient){
            selectedTool = SelectedTool.None;
            gameManager.gridView.VisualizeGarden();
            gameManager.toolPanel.ResetButtonColors();
            return;
        }
        
        selectedTool = SelectedTool.Nutrient;
        gameManager.gridView.VisualizeNutrientLevels();
    }

    private void OnRequestedMenu(){

        gameManager.confirmationPanel.Show($"Se perderá el progreso actual. Presiona 'Confirmar' para volver al menú.");

        gameManager.Transition(StateType.Confirmation, () => {
            gameManager.BackToMenu();
        });
    }

    // private void OnHealClicked(HealClickedEvent healClickedEvent){
    //     selectedTool = SelectedTool.Heal;
    //     gameManager.gridView.VisualizeHealLevels();
    // }

    public override void HandleEvent(Event gameEvent){
        
        Debug.Log("Received event");
        Debug.Log(gameEvent);

        switch(gameEvent.type){
            case EventType.CellHovered: OnCellHovered((CellHoveredEvent)gameEvent);
                break;
            case EventType.CellClicked: OnCellClicked((CellClickedEvent)gameEvent);
                break;
            case EventType.WaterClicked: OnWaterClicked((WaterClickedEvent)gameEvent);
                break;
            case EventType.NutrientClicked: OnNutrientClicked((NutrientClickedEvent)gameEvent);
                break;
            case EventType.HealClicked:
                break;
            case EventType.RequestedMenu: OnRequestedMenu();
                break;
            default:
                break;
        }

    }

}