using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace food_tracker_api.Models;

public partial class FoodTrackerContext : DbContext
{
    public FoodTrackerContext()
    {
    }

    public FoodTrackerContext(DbContextOptions<FoodTrackerContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Food> Foods { get; set; }

    public virtual DbSet<FoodLog> FoodLogs { get; set; }

    public virtual DbSet<FoodLogNutrientTotal> FoodLogNutrientTotals { get; set; }

    public virtual DbSet<FoodNutrient> FoodNutrients { get; set; }

    public virtual DbSet<Macro> Macros { get; set; }

    public virtual DbSet<Nutrient> Nutrients { get; set; }

    public virtual DbSet<Recipe> Recipes { get; set; }

    public virtual DbSet<RecipeIngredient> RecipeIngredients { get; set; }

    public virtual DbSet<RecipeNutrientTotal> RecipeNutrientTotals { get; set; }

    public virtual DbSet<Unit> Units { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=tcp:ai-assistant.database.windows.net,1433;Initial Catalog=food-tracker;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;Authentication='Active Directory Default';");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Food>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Foods__3213E83F1B95CCB3");

            entity.HasIndex(e => e.Barcode, "UQ__Foods__C16E36F87165A4B7").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("id");
            entity.Property(e => e.Barcode)
                .HasMaxLength(50)
                .HasColumnName("barcode");
            entity.Property(e => e.Brand)
                .HasMaxLength(255)
                .HasColumnName("brand");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(sysdatetimeoffset())")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.Foods)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("fk_food_created_by");
        });

        modelBuilder.Entity<FoodLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Food_Log__3213E83FF9B29E25");

            entity.ToTable("Food_Logs");

            entity.HasIndex(e => e.FoodId, "idx_food_logs_food_id");

            entity.HasIndex(e => e.RecipeId, "idx_food_logs_recipe_id");

            entity.HasIndex(e => e.UserId, "idx_food_logs_user_id");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("id");
            entity.Property(e => e.ConsumedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("consumed_at");
            entity.Property(e => e.FoodId).HasColumnName("food_id");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.RecipeId).HasColumnName("recipe_id");
            entity.Property(e => e.Unit)
                .HasMaxLength(50)
                .HasColumnName("unit");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.FoodLogs)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_log_user");
        });

        modelBuilder.Entity<FoodLogNutrientTotal>(entity =>
        {
            entity.HasKey(e => new { e.LogId, e.NutrientId }).HasName("pk_log_nutrient_totals");

            entity.ToTable("Food_Log_Nutrient_Totals");

            entity.Property(e => e.LogId).HasColumnName("log_id");
            entity.Property(e => e.NutrientId).HasColumnName("nutrient_id");
            entity.Property(e => e.TotalAmount)
                .HasColumnType("decimal(18, 4)")
                .HasColumnName("total_amount");

            entity.HasOne(d => d.Log).WithMany(p => p.FoodLogNutrientTotals)
                .HasForeignKey(d => d.LogId)
                .HasConstraintName("fk_log_nutrient_log");

            entity.HasOne(d => d.Nutrient).WithMany(p => p.FoodLogNutrientTotals)
                .HasForeignKey(d => d.NutrientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_log_nutrient_nutrient");
        });

        modelBuilder.Entity<FoodNutrient>(entity =>
        {
            entity.HasKey(e => new { e.FoodId, e.NutrientId }).HasName("pk_food_nutrients");

            entity.ToTable("Food_Nutrients");

            entity.HasIndex(e => e.FoodId, "idx_food_nutrients_food_id");

            entity.HasIndex(e => e.NutrientId, "idx_food_nutrients_nutrient_id");

            entity.Property(e => e.FoodId).HasColumnName("food_id");
            entity.Property(e => e.NutrientId).HasColumnName("nutrient_id");
            entity.Property(e => e.Amount)
                .HasColumnType("decimal(18, 4)")
                .HasColumnName("amount");

            entity.HasOne(d => d.Food).WithMany(p => p.FoodNutrients)
                .HasForeignKey(d => d.FoodId)
                .HasConstraintName("fk_food_nutrients_food");

            entity.HasOne(d => d.Nutrient).WithMany(p => p.FoodNutrients)
                .HasForeignKey(d => d.NutrientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_food_nutrients_nutrient");
        });

        modelBuilder.Entity<Macro>(entity =>
        {
            entity.HasKey(e => e.NutrientId).HasName("PK__Macros__AF6A14D71D633367");

            entity.Property(e => e.NutrientId)
                .ValueGeneratedNever()
                .HasColumnName("nutrient_id");
            entity.Property(e => e.KcalPerGram)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("kcal_per_gram");

            entity.HasOne(d => d.Nutrient).WithOne(p => p.Macro)
                .HasForeignKey<Macro>(d => d.NutrientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_macro_nutrient");
        });

        modelBuilder.Entity<Nutrient>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_nutrients");

            entity.HasIndex(e => e.Name, "UQ__Nutrient__72E12F1B8FDB8E44").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.Unit)
                .HasMaxLength(10)
                .HasColumnName("unit");

            entity.HasOne(d => d.UnitNavigation).WithMany(p => p.Nutrients)
                .HasForeignKey(d => d.Unit)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_nutrients_unit");
        });

        modelBuilder.Entity<Recipe>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Recipes__3213E83F795039DC");

            entity.HasIndex(e => new { e.UserId, e.Name }, "uq_user_recipe_name").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("created_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Instructions).HasColumnName("instructions");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.Recipes)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("fk_recipe_user");
        });

        modelBuilder.Entity<RecipeIngredient>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Recipe_I__3213E83F0E9EB0C2");

            entity.ToTable("Recipe_Ingredients");

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("id");
            entity.Property(e => e.FoodId).HasColumnName("food_id");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.RecipeId).HasColumnName("recipe_id");
            entity.Property(e => e.SubRecipeId).HasColumnName("sub_recipe_id");
            entity.Property(e => e.Unit)
                .HasMaxLength(50)
                .HasColumnName("unit");

            entity.HasOne(d => d.Recipe).WithMany(p => p.RecipeIngredients)
                .HasForeignKey(d => d.RecipeId)
                .HasConstraintName("fk_recipe_ingredient_recipe");
        });

        modelBuilder.Entity<RecipeNutrientTotal>(entity =>
        {
            entity.HasKey(e => new { e.RecipeId, e.NutrientId }).HasName("pk_recipe_nutrient_totals");

            entity.ToTable("Recipe_Nutrient_Totals");

            entity.Property(e => e.RecipeId).HasColumnName("recipe_id");
            entity.Property(e => e.NutrientId).HasColumnName("nutrient_id");
            entity.Property(e => e.TotalAmount)
                .HasColumnType("decimal(18, 4)")
                .HasColumnName("total_amount");

            entity.HasOne(d => d.Nutrient).WithMany(p => p.RecipeNutrientTotals)
                .HasForeignKey(d => d.NutrientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_recipe_nutrient_nutrient");

            entity.HasOne(d => d.Recipe).WithMany(p => p.RecipeNutrientTotals)
                .HasForeignKey(d => d.RecipeId)
                .HasConstraintName("fk_recipe_nutrient_recipe");
        });

        modelBuilder.Entity<Unit>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pk_units");

            entity.Property(e => e.Id)
                .HasMaxLength(10)
                .HasColumnName("id");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .HasColumnName("type");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3213E83F12A4AD95");

            entity.HasIndex(e => e.B2cUserId, "UQ__Users__F4D101430B6F7325").IsUnique();

            entity.Property(e => e.Id)
                .HasDefaultValueSql("(newid())")
                .HasColumnName("id");
            entity.Property(e => e.B2cUserId)
                .HasMaxLength(255)
                .HasColumnName("b2c_user_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.FullName)
                .HasMaxLength(255)
                .HasColumnName("full_name");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
