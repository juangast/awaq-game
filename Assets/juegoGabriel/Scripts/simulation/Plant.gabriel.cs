using System;


/// <summary>
/// Entity that lives on a 'GridCell' and consumes resources from it.
/// It contains internal health, water and nutrient levels.
/// </summary>
public class Plant{

    // Resource constrains (constant)
    protected int maxHealth {get;set;}
    protected int maxWaterCapacity {get;set;}
    protected int maxNutrientCapacity {get;set;}

    public int waterNeeded {get;set;}
    public int nutrientsNeeded {get;set;}
    public int absorptionCapacity {get;set;}

    // Current state (variable)
    public int health {get;set;}
    public int water {get;set;}
    public int nutrients {get;set;}

    public Plant(){

        // Constrains
        maxHealth           = 10;
        maxWaterCapacity    = 15;
        maxNutrientCapacity = 15;
        waterNeeded         = 8;
        nutrientsNeeded     = 8;
        absorptionCapacity  = 5;

        // setial state
        health =  UnityEngine.Random.Range(0, 10);
        water  = waterNeeded;
        nutrients = nutrientsNeeded;
    }

    public void Absorb(GridCell soil){
        
        if(soil.water <= 0) return;

        float nutrientConcentration = (float)soil.nutrients / soil.water;

        int waterAbsorption = Math.Min(
            maxWaterCapacity - water,
            Math.Min(
                soil.water,
                absorptionCapacity
            )
        );

        int nutrientAbsorption = Math.Min(
            maxNutrientCapacity - nutrients,
            Math.Min(
                (int)Math.Ceiling(waterAbsorption * nutrientConcentration),
                soil.nutrients
            )
        );

        water      += waterAbsorption;
        soil.water -= waterAbsorption;

        nutrients      += nutrientAbsorption;
        soil.nutrients -= nutrientAbsorption;

        ClampResources();
        soil.ClampResources();
    }

    public void Update(){
        
        int waterDeficit = waterNeeded - water;
        int nutrientDeficit = nutrientsNeeded - nutrients;

        if (waterDeficit > 0 || nutrientDeficit > 0){
            health -= 2;
        }
        else {
            health += 1;
        }

        water -= waterNeeded;
        nutrients -= nutrientsNeeded;

        ClampResources();
    }

    public void ClampResources(){
        health     = Math.Max(0, Math.Min(maxHealth, health));
        water      = Math.Max(0, Math.Min(maxWaterCapacity,water));
        nutrients  = Math.Max(0, Math.Min(maxNutrientCapacity, nutrients));
    }

    public void Heal(int healPower){
        health = Math.Min(maxHealth, health + healPower);
    }
};