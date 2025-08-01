using System;
using System.Collections.Generic;

namespace food_tracker_api.Models;

public partial class User
{
    public Guid Id { get; set; }

    public string B2cUserId { get; set; } = null!;

    public string? Email { get; set; }

    public string? FullName { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<FoodLog> FoodLogs { get; set; } = new List<FoodLog>();

    public virtual ICollection<Food> Foods { get; set; } = new List<Food>();

    public virtual ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();
}
