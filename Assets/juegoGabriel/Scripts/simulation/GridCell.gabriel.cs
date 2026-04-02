/// <summary>
/// Unit that is part of the main 'Grid'. It has individual water and nutrient levels
/// and can possess a plant that feeds from it on every turn.
/// </summary>
public class GridCell{
    
    // Resource constrains (constant)
    private int maxWaterCapacity {get;init;}
    private int maxNutrientCapacity {get;init;}

    // Current state (variable)
    public int water {get;set;}
    public int nutrients {get;set;}

    // Aggregates
    private Plant plant {get;set;}

    public GridCell(){
        maxWaterCapacity    = 15;
        maxNutrientCapacity = 15;
    }

    public void UpdatePlant(){
        
        if(!HasPlant()) return;
        
        plant.Absorb(this); 
        plant.Update();

        if(plant.health <= 0) {
            plant = null;
        }
    }

    // Helpers
    public void ClampResources(){
        soil.water     = Math.Max(0, Math.Min(maxWaterCapacity, soil.water));
        soil.nutrients = Math.Max(0, Math.Min(maxNutrientCapacity, soil.nutrients));
    }

    public bool BindPlant(Plant plant){

        if(HasPlant()) return false;

        this.plant = plant;

        return true;
    }

    public Plant UnBindPlant(){
        
        if(!HasPlant()) return null;

        Plant tmp = plant;

        plant = null;

        return tmp;
    }

    public bool HasPlant(){
        return plant != null;
    }
}