using System;
using System.Collections.Generic;

namespace food_tracker_api.Models;

public partial class Unit
{
    public string Id { get; set; } = null!;

    public string Type { get; set; } = null!;

    public virtual ICollection<Nutrient> Nutrients { get; set; } = new List<Nutrient>();
}
