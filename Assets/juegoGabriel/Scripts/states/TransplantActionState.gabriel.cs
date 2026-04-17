using System;
using UnityEngine;

public class TransplantActionState : GameState {

    public override StateType type => StateType.Transplant;

    private int? firstX = null;
    private int? firstY = null;

    public TransplantActionState(GameManager gameManager) : base(gameManager){}

    public override void Update(){
        gameManager.pointCounter.SetCount(gameManager.actionPoints);

        if(gameManager.actionPoints < 2) gameManager.NextRound();
    }

    public override void OnEnter(Action callback = null){
        Debug.Log("Entering transplant state");
        gameManager.gridView.VisualizeGarden();
        gameManager.toolPanel.MarkTransplant();
        gameManager.sfx.PlayDigSound();

        firstX = null;
        firstY = null;

        if(callback != null) callback();
    }

    public override void OnExit(){
        firstX = null;
        firstY = null;
    }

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

        if(firstX == null || firstY == null){
            var cell = gameManager.grid.GetCell(x, y);

            if (cell == null || !cell.HasPlant()){
                Debug.Log("Transplant tool requires selecting a cell with a plant first.");
                return;
            }

            firstX = x;
            firstY = y;
            Debug.Log($"First cell selected at ({x}, {y})");
            return;
        }

        int sourceX = firstX.Value;
        int sourceY = firstY.Value;
        int targetX = x;
        int targetY = y;

        if(sourceX == targetX && sourceY == targetY){
            Debug.Log("Cannot transplant to the same cell.");
            firstX = null;
            firstY = null;
            return;
        }

        var sourceCell = gameManager.grid.GetCell(sourceX, sourceY);
        var targetCell = gameManager.grid.GetCell(targetX, targetY);

        string message;
        if(targetCell.HasPlant()){
            message = $"Puntos de accion: -2\nIntercambiar plantas en ({sourceX}, {sourceY}) y ({targetX}, {targetY})";
        } else {
            message = $"Puntos de accion: -2\nTransplantar planta de ({sourceX}, {sourceY}) a ({targetX}, {targetY})";
        }

        gameManager.confirmationPanel.Show(message);

        int points = gameManager.actionPoints;

        gameManager.Transition(StateType.Confirmation, () => {
            var source = gameManager.grid.GetCell(sourceX, sourceY);
            var target = gameManager.grid.GetCell(targetX, targetY);

            Plant sourcePlant = source.UnBindPlant();
            Plant targetPlant = target.UnBindPlant();

            target.BindPlant(sourcePlant);

            if(targetPlant != null){
                source.BindPlant(targetPlant);
            }

            gameManager.actionPoints = points - 2;
            gameManager.sfx.PlayDigSound();
        });

        firstX = null;
        firstY = null;
    }

    public override void HandleEvent(Event gameEvent){

        switch(gameEvent.type){
            case EventType.CellHovered: OnCellHovered((CellHoveredEvent)gameEvent);
                break;
            case EventType.CellClicked: OnCellClicked((CellClickedEvent)gameEvent);
                break;
            case EventType.TransplantClicked:
                gameManager.toolPanel.ResetButtonColors();
                gameManager.Transition(StateType.Decision);
                break;
            case EventType.WaterClicked:
            case EventType.NutrientClicked:
            case EventType.HealClicked:
            case EventType.RequestedMenu:
                // Re-dispatch to decision state
                gameManager.Transition(StateType.Decision, () => { gameManager.Dispatch(gameEvent); });
                break;
            default:
                break;
        }
    }
}