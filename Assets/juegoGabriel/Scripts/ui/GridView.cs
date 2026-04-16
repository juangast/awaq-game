using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

/// <summary>
/// This class is responsible for rendering the grid and handling user interactions with it.
/// It decouples the game logic from the UI and serves as a bridge between them.
/// </summary>
public class GridView : MonoBehaviour {

    private enum RenderMode {
        Garden,
        WaterLevels,
        NutrientLevels
    }

    private RenderMode currentRenderMode = RenderMode.Garden;

    // TODO: Remove these hardcoded references to tiles and use a dedicated TileLocator class.
    public Tile whiteTile;
    public Tile emptySoil;
    public Tile healthyPlant;
    public Tile exposedPlant;
    public Tile vulnerablePlant;
    public Tile criticalPlant;
    public Tile deadPlant;

    // Selection
    private int selectedX = -1;
    private int selectedY = -1;

    // UI elements
    public Tilemap gardenTilemap;
    public Tilemap heatmapTilemap;
    public int offsetX = 0;
    public int offsetY = 0;
    
    // References to game logic
    private GameManager gameManager;
    private Grid grid;

    void Start(){
        gameManager = FindFirstObjectByType<GameManager>();

        grid = gameManager.grid;

        for (int x = 0; x < 11; x++){
            for (int y = 0; y < 11; y++){
                Vector3Int position = new Vector3Int(x + offsetX, y + offsetY, 0);
                gardenTilemap.SetTileFlags(position, TileFlags.None);
            }
        }

        RenderGarden();
    }

    void Update(){
        Vector3Int tileCoords = ResolveTileCoords();
        Vector3Int gridCoords = ResolveGridCoords(tileCoords);

        int prevSelectedX = selectedX;
        int prevSelectedY = selectedY;

        if (gridCoords.x >= 0 && gridCoords.x < 11 && gridCoords.y >= 0 && gridCoords.y < 11){
            selectedX = gridCoords.x;
            selectedY = gridCoords.y;
        } else {
            selectedX = -1;
            selectedY = -1;
            return;

        }

        // Events are sent to the GameManager and handled by the current GameState.

        if(prevSelectedX == selectedX && prevSelectedY == selectedY){

            CellHoveredEvent hoverEvent = new CellHoveredEvent(new Vector3Int(selectedX, selectedY, 0));
            
            gameManager.Dispatch(hoverEvent);

            RenderGarden();
        }

        if (Mouse.current.leftButton.wasPressedThisFrame){

            CellClickedEvent clickEvent = new CellClickedEvent(new Vector3Int(selectedX, selectedY, 0));

            gameManager.Dispatch(clickEvent);

            RenderGarden();
        }
    }

    private Tile ChooseCellTile(Plant plant){

        if(plant == null)       return emptySoil;
        if(plant.health >= 10)  return healthyPlant;
        if(plant.health >= 8)   return exposedPlant;
        if(plant.health >= 5)   return vulnerablePlant;
        if(plant.health > 0)    return criticalPlant;
        
        return deadPlant;
    }

    /// <summary>
    /// Renders a single cell tile based on its state (e.g. presence of plant, water level, etc.)
    /// </summary>
    private void RenderCellTile(int x, int y){

        GridCell cell = grid.GetCell(x, y);   

        if(cell == null) return;

        Plant plant = cell.plant;        

        Vector3Int position = new Vector3Int(x + offsetX, y + offsetY, 0);

        Tile tileToRender = ChooseCellTile(plant);

        gardenTilemap.SetTile(position, tileToRender);

        // Render water/nutrient levels on top of cell (if are enabled)

        // Clear heatmap tile
        heatmapTilemap.SetTile(position, null);
    
        if(currentRenderMode == RenderMode.Garden) return;

        Color valueColor = currentRenderMode == RenderMode.WaterLevels ? Color.blue : Color.orange;        
        float value      = currentRenderMode == RenderMode.WaterLevels ? cell.water : cell.nutrients;

        value += grid.waterFlowDelta[x, y]; // TODO: This is a temporary solution to visualize the effect of inputs and flows on the heatmap. We should extract this logic to a dedicated HeatmapRenderer class that can access the deltas without coupling them to the GridView.

        float t = Mathf.Clamp01(value / 15f);
        Color color = Color.Lerp(Color.white, valueColor, t);
        color.a = 0.6f; 

        heatmapTilemap.SetTile(position, whiteTile);
        heatmapTilemap.SetTileFlags(position, TileFlags.None);
        heatmapTilemap.SetColor(position, color);
    }

    public void RenderGarden(){
        for (int x = 0; x < 11; x++){
            for (int y = 0; y < 11; y++) RenderCellTile(x, y);
        }
    }

    /// <summary>
    /// Map cursor position to absolute tile coordinates.
    /// </summary>
    private Vector3Int ResolveTileCoords(){
        
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
        Vector3Int cellPos = gardenTilemap.WorldToCell(worldPos);      
        
        cellPos.z = 0;

        return cellPos;
    }

    /// <summary>
    /// Map absolute tile coordinates to grid coordinates.
    /// </summary>
    private Vector3Int ResolveGridCoords(Vector3Int tileCoords){
        return new Vector3Int(tileCoords.x - offsetX, tileCoords.y - offsetY, 0);
    }

    public void VisualizeWaterLevels(){
        currentRenderMode = RenderMode.WaterLevels;   
        RenderGarden();     
    }
    public void VisualizeNutrientLevels(){
        currentRenderMode = RenderMode.NutrientLevels;        
        RenderGarden();
    }

    public void VisualizeGarden(){
        currentRenderMode = RenderMode.Garden;        
        RenderGarden();
    }
}