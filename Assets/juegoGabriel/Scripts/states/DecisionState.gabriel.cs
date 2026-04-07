using UnityEngine;

public class DecisionState : GameState {


    private enum SelectedTool{
        None,
        Water,
        Nutrient,
        Heal
    }

    private SelectedTool selectedTool = SelectedTool.None;

    public override StateType type => StateType.Decision;

    public DecisionState(GameManager gameManager) : base(gameManager){}

    public override void OnEnter(){
        Debug.Log("Entering decision state");
    }

    public override void OnExit(){
        Debug.Log("Exiting decision state");
    }

    public override void Update(){}

    public override void HandleEvent(Event gameEvent){
        
        switch(gameEvent.type){
            case EventType.CellHovered:

                if (selectedTool == SelectedTool.None) break;

                CellHoveredEvent cellEvent = gameEvent as CellHoveredEvent;
                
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

                break;
            case EventType.CellClicked:
                break;
            case EventType.WaterClicked:
                selectedTool = SelectedTool.Water;
                gameManager.gridView.VisualizeWaterLevels();
                break;
            case EventType.NutrientClicked:
                selectedTool = SelectedTool.Nutrient;
                gameManager.gridView.VisualizeNutrientLevels();
                break;
            case EventType.HealClicked:
                break;
            default:
                break;
        }

    }

}