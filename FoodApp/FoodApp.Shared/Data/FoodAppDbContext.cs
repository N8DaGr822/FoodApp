using Microsoft.EntityFrameworkCore;
using FoodApp.Shared.Models;

namespace FoodApp.Shared.Data;

public class FoodAppDbContext : DbContext
{
    public FoodAppDbContext(DbContextOptions<FoodAppDbContext> options) : base(options)
    {
    }

    public DbSet<Recipe> Recipes { get; set; }
    public DbSet<Ingredient> Ingredients { get; set; }
    public DbSet<Instruction> Instructions { get; set; }
    public DbSet<Step> Steps { get; set; }
    public DbSet<StepIngredient> StepIngredients { get; set; }
    public DbSet<Equipment> Equipment { get; set; }
    public DbSet<NutritionalInfo> NutritionalInfo { get; set; }
    public DbSet<DietaryProperties> DietaryProperties { get; set; }
    public DbSet<Credits> Credits { get; set; }
    public DbSet<Scores> Scores { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Recipe entity
        modelBuilder.Entity<Recipe>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.ImageUrl).HasMaxLength(500);
            entity.Property(e => e.Difficulty).HasMaxLength(50);
            entity.Property(e => e.Category).HasMaxLength(100);
            
            // Configure collections as JSON
            entity.Property(e => e.Tags).HasConversion(
                v => string.Join(',', v),
                v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList());
            
            entity.Property(e => e.Cuisines).HasConversion(
                v => string.Join(',', v),
                v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList());
            
            entity.Property(e => e.MealTypes).HasConversion(
                v => string.Join(',', v),
                v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList());
            
            entity.Property(e => e.Occasions).HasConversion(
                v => string.Join(',', v),
                v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList());
        });

        // Configure Ingredient entity
        modelBuilder.Entity<Ingredient>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.NameClean).HasMaxLength(200);
            entity.Property(e => e.Unit).HasMaxLength(50);
            entity.Property(e => e.Original).HasMaxLength(500);
            entity.Property(e => e.Aisle).HasMaxLength(100);
            entity.Property(e => e.Consistency).HasMaxLength(100);
            entity.Property(e => e.Image).HasMaxLength(500);
            
            // Configure Measures as owned entity
            entity.OwnsOne(e => e.Measures, measures =>
            {
                measures.OwnsOne(m => m.Metric);
                measures.OwnsOne(m => m.Us);
            });
        });

        // Configure Instruction entity
        modelBuilder.Entity<Instruction>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
        });

        // Configure Step entity
        modelBuilder.Entity<Step>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.StepText).IsRequired().HasMaxLength(2000);
        });

        // Configure StepIngredient entity
        modelBuilder.Entity<StepIngredient>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Image).HasMaxLength(500);
        });

        // Configure Equipment entity
        modelBuilder.Entity<Equipment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Image).HasMaxLength(500);
        });

        // Configure NutritionalInfo entity
        modelBuilder.Entity<NutritionalInfo>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
        });

        // Configure DietaryProperties entity
        modelBuilder.Entity<DietaryProperties>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
        });

        // Configure Credits entity
        modelBuilder.Entity<Credits>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
        });

        // Configure Scores entity
        modelBuilder.Entity<Scores>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
        });

        // Configure relationships
        modelBuilder.Entity<Recipe>()
            .HasMany(r => r.Ingredients)
            .WithOne()
            .HasForeignKey("RecipeId")
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Recipe>()
            .HasMany(r => r.Instructions)
            .WithOne()
            .HasForeignKey("RecipeId")
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Recipe>()
            .HasOne(r => r.NutritionalInfo)
            .WithOne()
            .HasForeignKey<NutritionalInfo>("RecipeId")
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Recipe>()
            .HasOne(r => r.DietaryProperties)
            .WithOne()
            .HasForeignKey<DietaryProperties>("RecipeId")
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Recipe>()
            .HasOne(r => r.Credits)
            .WithOne()
            .HasForeignKey<Credits>("RecipeId")
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Recipe>()
            .HasOne(r => r.Scores)
            .WithOne()
            .HasForeignKey<Scores>("RecipeId")
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Instruction>()
            .HasMany(i => i.Steps)
            .WithOne()
            .HasForeignKey("InstructionId")
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Step>()
            .HasMany(s => s.Ingredients)
            .WithOne()
            .HasForeignKey("StepId")
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Step>()
            .HasMany(s => s.Equipment)
            .WithOne()
            .HasForeignKey("StepId")
            .OnDelete(DeleteBehavior.Cascade);
    }
} 