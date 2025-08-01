using System;
using System.Collections.Generic;

namespace food_tracker_api.Models;

public partial class RecipeNutrientTotal
{
    public Guid RecipeId { get; set; }

    public Guid NutrientId { get; set; }

    public decimal TotalAmount { get; set; }

    public virtual Nutrient Nutrient { get; set; } = null!;

    public virtual Recipe Recipe { get; set; } = null!;
}
