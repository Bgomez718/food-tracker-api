using System;
using System.Collections.Generic;

namespace food_tracker_api.Models;

public partial class RecipeIngredient
{
    public Guid Id { get; set; }

    public Guid RecipeId { get; set; }

    public Guid? FoodId { get; set; }

    public Guid? SubRecipeId { get; set; }

    public double Quantity { get; set; }

    public string Unit { get; set; } = null!;

    public virtual Recipe Recipe { get; set; } = null!;
}
