using System;
using System.Collections.Generic;

namespace food_tracker_api.Models;

public partial class Macro
{
    public Guid NutrientId { get; set; }

    public decimal KcalPerGram { get; set; }

    public virtual Nutrient Nutrient { get; set; } = null!;
}
