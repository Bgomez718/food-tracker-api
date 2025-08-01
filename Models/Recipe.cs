using System;
using System.Collections.Generic;

namespace food_tracker_api.Models;

public partial class Recipe
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string? Instructions { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();

    public virtual ICollection<RecipeNutrientTotal> RecipeNutrientTotals { get; set; } = new List<RecipeNutrientTotal>();

    public virtual User User { get; set; } = null!;
}
