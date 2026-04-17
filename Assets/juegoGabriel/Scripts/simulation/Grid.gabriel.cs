using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

/// <summary>
/// Main model which contains all cells and plants to be
/// updated on each simulation turn. Simulation rules are encapsulated on this class and its aggregates.
/// </summary>
public class Grid {

    // TODO : Documentation and testing for this class is pending.

    private GridCell[,] cells;

    // External input parameters

    private Vector2Int selectedCell;
    private int waterInput;
    private int nutrientInput;

    // Double buffering for simulation and pre-visualization.

    public int[,] waterFlowDelta { get; private set; }
    public int[,] nutrientFlowDelta { get; private set; }

    // Grid dimensions (defined by GameManager).
    private int width;
    private int height;

    private const int PROPAGATION_THRESHOLD = 8;

    public Grid(int width, int height){

        this.width = width;
        this.height = height;

        cells = new GridCell[width, height];
        waterFlowDelta = new int[width, height];
        nutrientFlowDelta = new int[width, height];

        for (int x = 0; x < width; x++){
            for (int y = 0; y < height; y++){
                GridCell cell = new GridCell();

                float rand = Random.Range(0f, 1f);

                if (rand < 0.5f){
                    cell.BindPlant(new Plant());
                }

                cells[x,y] = cell;       
            }
        }
    }

    public GridCell GetCell(int x, int y){
        return cells[x, y];
    }

    public void SimulateTurn(){
        Preview();
        UpdatePlants();
        Commit();
    }

    /// <summary>
    /// Simulates water flow between adjacent cells based on their current water levels.
    /// This method does not mutate the grid directly but instead calculates deltas to be applied after the simulation step to avoid order dependencies.
    /// </summary>
    public void Preview(){

        // TODO: This method needs testing and refinement.

        waterFlowDelta = new int[width, height];
        nutrientFlowDelta = new int[width, height];

        ApplyInputs();

        for (int x = 0; x < width; x++){
            for (int y = 0; y < height; y++){
                var cell = cells[x, y];

                int available = cell.water;

                if(selectedCell != null && selectedCell.x == x && selectedCell.y == y){
                    available += waterInput;

                    Debug.Log($"Applying water input of {waterInput} to selected cell ({x}, {y}). New available water: {available}");
                }

                available += waterFlowDelta[x, y];

                if (available < PROPAGATION_THRESHOLD) continue;

                Debug.Log($"Simulating flow for cell ({x}, {y}) with water level {cell.water}");


                var neighbors = GetNeighbors(x, y);

                foreach (var (nx, ny) in neighbors){

                    if (available <= 0) break;

                    var neighbor = cells[nx, ny];

                    if (available < neighbor.water) continue;

                    waterFlowDelta[x, y]   -= 1;
                    waterFlowDelta[nx, ny] += 1;


                    available--;
                }
            }
        }
    }

    /// <summary>
    /// Applies the calculated water and nutrient flow deltas to the grid cells. 
    /// This should be called after calling SimulateWaterFlow().
    /// </summary>
    public void Commit(){
        for (int x = 0; x < width; x++){
            for (int y = 0; y < height; y++){
                cells[x, y].water += waterFlowDelta[x, y];
                cells[x, y].nutrients += nutrientFlowDelta[x, y];
                cells[x, y].ClampResources();

                // Reset deltas after applying
                waterFlowDelta[x, y] = 0;
                nutrientFlowDelta[x, y] = 0;
            }
        }
    }
    private void UpdatePlants(){
        for (int x = 0; x < width; x++){
            for (int y = 0; y < height; y++){
                cells[x, y].UpdatePlant();
            }
        }
    }
    
    private List<(int, int)> GetNeighbors(int x, int y){

        var neighbors = new List<(int, int)>();

        if (x > 0) neighbors.Add((x - 1, y));
        if (x < width - 1) neighbors.Add((x + 1, y));
        if (y > 0) neighbors.Add((x, y - 1));
        if (y < height - 1) neighbors.Add((x, y + 1));

        return neighbors;
    }

    public void SetSelectedCell(int x, int y){
        selectedCell = new Vector2Int(x, y);
    }

    public void SetWaterInput(int amount){
        waterInput = amount;
    }

    public void SetNutrientInput(int amount){
        nutrientInput = amount;
    }

    private void ApplyInputs(){
        if (selectedCell == null) return;

        int x = selectedCell.x;
        int y = selectedCell.y;

        waterFlowDelta[x, y]    += waterInput;
        nutrientFlowDelta[x, y] += nutrientInput;

        waterInput = 0;
        nutrientInput = 0;
    }

    /// <summary>
    /// Counts the total number of plants in the grid.
    /// </summary>
    public int CountTotalPlants(){
        int count = 0;
        for (int x = 0; x < width; x++){
            for (int y = 0; y < height; y++){
                if (cells[x, y].plant != null){
                    count++;
                }
            }
        }
        return count;
    }

    /// <summary>
    /// Counts the number of alive plants (health > 0) in the grid.
    /// </summary>
    public int CountAlivePlants(){
        int count = 0;
        for (int x = 0; x < width; x++){
            for (int y = 0; y < height; y++){
                if (cells[x, y].plant != null && cells[x, y].plant.health > 0){
                    count++;
                }
            }
        }
        return count;
    }

    /// <summary>
    /// Counts the number of dead plants (health <= 0) in the grid.
    /// </summary>
    public int CountDeadPlants(){
        int count = 0;
        for (int x = 0; x < width; x++){
            for (int y = 0; y < height; y++){
                if (cells[x, y].plant != null && cells[x, y].plant.health <= 0){
                    count++;
                }
            }
        }
        return count;
    }
}