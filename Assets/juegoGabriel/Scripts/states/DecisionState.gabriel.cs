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

        

    }

    private void OnWaterClicked(WaterClickedEvent waterClickedEvent){
        selectedTool = SelectedTool.Water;
        gameManager.gridView.VisualizeWaterLevels();
    }

    private void OnNutrientClicked(NutrientClickedEvent nutrientClickedEvent){
        selectedTool = SelectedTool.Nutrient;
        gameManager.gridView.VisualizeNutrientLevels();
    }

    // private void OnHealClicked(HealClickedEvent healClickedEvent){
    //     selectedTool = SelectedTool.Heal;
    //     gameManager.gridView.VisualizeHealLevels();
    // }

    public override void HandleEvent(Event gameEvent){
        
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
            default:
                break;
        }

    }

}