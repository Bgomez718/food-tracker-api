using System;
using System.Collections.Generic;

namespace food_tracker_api.Models;

public partial class FoodNutrient
{
    public Guid FoodId { get; set; }

    public Guid NutrientId { get; set; }

    public decimal Amount { get; set; }

    public virtual Food Food { get; set; } = null!;

    public virtual Nutrient Nutrient { get; set; } = null!;
}
