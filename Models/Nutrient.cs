using System;
using System.Collections.Generic;

namespace food_tracker_api.Models;

public partial class Nutrient
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string Unit { get; set; } = null!;

    public virtual ICollection<FoodLogNutrientTotal> FoodLogNutrientTotals { get; set; } = new List<FoodLogNutrientTotal>();

    public virtual ICollection<FoodNutrient> FoodNutrients { get; set; } = new List<FoodNutrient>();

    public virtual Macro? Macro { get; set; }

    public virtual ICollection<RecipeNutrientTotal> RecipeNutrientTotals { get; set; } = new List<RecipeNutrientTotal>();

    public virtual Unit UnitNavigation { get; set; } = null!;
}
