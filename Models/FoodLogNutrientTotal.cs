using System;
using System.Collections.Generic;

namespace food_tracker_api.Models;

public partial class FoodLogNutrientTotal
{
    public Guid LogId { get; set; }

    public Guid NutrientId { get; set; }

    public decimal TotalAmount { get; set; }

    public virtual FoodLog Log { get; set; } = null!;

    public virtual Nutrient Nutrient { get; set; } = null!;
}
