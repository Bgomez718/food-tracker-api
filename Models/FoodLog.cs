using System;
using System.Collections.Generic;

namespace food_tracker_api.Models;

public partial class FoodLog
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid? FoodId { get; set; }

    public Guid? RecipeId { get; set; }

    public double Quantity { get; set; }

    public string? Unit { get; set; }

    public DateTime? ConsumedAt { get; set; }

    public virtual ICollection<FoodLogNutrientTotal> FoodLogNutrientTotals { get; set; } = new List<FoodLogNutrientTotal>();

    public virtual User User { get; set; } = null!;
}
