using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;


/// <summary>
/// This class is responsible for rendering the grid and handling user interactions with it.
/// It decouples the game logic from the UI and serves as a bridge between them.
/// </summary>
public class GridView : MonoBehaviour {

    // TODO: Remove these hardcoded references to tiles and use a dedicated TileLocator class.
    public Tile debugTile;
    public Tile debugTile2;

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
        }

        if (Mouse.current.leftButton.wasPressedThisFrame){

            CellClickedEvent clickEvent = new CellClickedEvent(new Vector3Int(selectedX, selectedY, 0));

            gameManager.Dispatch(clickEvent);
        }
    }

    /// <summary>
    /// Renders a single cell tile based on its state (e.g. presence of plant, water level, etc.)
    /// </summary>
    private void RenderCellTile(int x, int y){

        GridCell cell = grid.GetCell(x, y);   

        if(cell == null) return;

        Plant plant = cell.plant;        

        Vector3Int position = new Vector3Int(x + offsetX, y + offsetY, 0);

        if (plant != null){
            gardenTilemap.SetTile(new Vector3Int(x + offsetX, y + offsetY, 0), debugTile2);
            gardenTilemap.SetColor(position, Color.skyBlue);
        } else {
            gardenTilemap.SetTile(position, debugTile);
            gardenTilemap.SetColor(position, Color.skyBlue);
        }
    }

    private void RenderGarden(){
        for (int x = 0; x < 11; x++){
            for (int y = 0; y < 11; y++) RenderCellTile(x, y);
        }
    }

    /// <summary>
    /// Map cursor position to absolute tile coordinates.
    /// </summary>
    Vector3Int ResolveTileCoords(){
        
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
        Vector3Int cellPos = gardenTilemap.WorldToCell(worldPos);      
        
        cellPos.z = 0;

        return cellPos;
    }

    /// <summary>
    /// Map absolute tile coordinates to grid coordinates.
    /// </summary>
    Vector3Int ResolveGridCoords(Vector3Int tileCoords){
        return new Vector3Int(tileCoords.x - offsetX, tileCoords.y - offsetY, 0);
    }
}