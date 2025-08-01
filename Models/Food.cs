using System;
using System.Collections.Generic;

namespace food_tracker_api.Models;

public partial class Food
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Brand { get; set; }

    public string? Barcode { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? CreatedAt { get; set; }

    public virtual User CreatedByNavigation { get; set; } = null!;

    public virtual ICollection<FoodNutrient> FoodNutrients { get; set; } = new List<FoodNutrient>();
}
