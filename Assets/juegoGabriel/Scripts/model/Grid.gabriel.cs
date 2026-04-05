using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Main model which contains all cells and plants to be
/// updated on each simulation turn. Simulation rules are encapsulated on this class and its aggregates.
/// </summary>
public class Grid {

    // TODO : Documentation and testing for this class is pending.

    private GridCell[,] cells;
    private int width;
    private int height;

    private const int PROPAGATION_THRESHOLD = 5;

    public Grid(int width, int height){

        this.width = width;
        this.height = height;

        cells = new GridCell[width, height];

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
        SimulateWaterFlow();
        UpdatePlants();
    }

    private void SimulateWaterFlow(){

        // TODO: This method needs testing and refinement.

        int[,] delta = new int[width, height];

        for (int x = 0; x < width; x++){
            for (int y = 0; y < height; y++){
                var cell = cells[x, y];

                if (cell.water < PROPAGATION_THRESHOLD) continue;

                int available = cell.water;

                var neighbors = GetNeighbors(x, y);

                foreach (var (nx, ny) in neighbors){

                    if (available <= 0) break;

                    var neighbor = cells[nx, ny];

                    if (cell.water > neighbor.water){
                        delta[x, y]   -= 1;
                        delta[nx, ny] += 1;
                        available--;
                    }
                }
            }
        }

        for (int x = 0; x < width; x++){
            for (int y = 0; y < height; y++){
                cells[x, y].water += delta[x, y];
                cells[x, y].ClampResources();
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
}