using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FoodApp.Shared.Models;

public class Ingredient
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(200)]
    public string NameClean { get; set; } = string.Empty;

    [Column(TypeName = "decimal(10,2)")]
    public double Amount { get; set; }

    [MaxLength(50)]
    public string Unit { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Original { get; set; } = string.Empty;

    public List<string> Meta { get; set; } = new();

    [MaxLength(100)]
    public string Aisle { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Consistency { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Image { get; set; }

    public Measures? Measures { get; set; }
}

public class Measures
{
    [Required]
    public bool HasMeasures { get; set; } = false;
    
    public Measure? Metric { get; set; }
    public Measure? Us { get; set; }
}

public class Measure
{
    [Column(TypeName = "decimal(10,2)")]
    public double Amount { get; set; }

    [MaxLength(50)]
    public string UnitShort { get; set; } = string.Empty;

    [MaxLength(100)]
    public string UnitLong { get; set; } = string.Empty;
}

public class NutritionalInfo
{
    [Key]
    public int Id { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public double Calories { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public double Protein { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public double Carbs { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public double Fat { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public double Fiber { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public double Cholesterol { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public double Sodium { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public double Sugar { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public double NetCarbs { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public double SaturatedFat { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public double UnsaturatedFat { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public double TransFat { get; set; }
}

public class Recipe
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    [MaxLength(500)]
    public string ImageUrl { get; set; } = string.Empty;

    public List<string> Images { get; set; } = new();

    public int Servings { get; set; }

    public int CookTime { get; set; }

    public int PrepTime { get; set; }

    public int TotalTime { get; set; }

    [MaxLength(50)]
    public string Difficulty { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Category { get; set; } = string.Empty;

    public List<string> Tags { get; set; } = new();

    public List<string> Cuisines { get; set; } = new();

    public List<string> MealTypes { get; set; } = new();

    public List<string> Occasions { get; set; } = new();

    public List<Ingredient> Ingredients { get; set; } = new();

    public List<Instruction> Instructions { get; set; } = new();

    public NutritionalInfo? NutritionalInfo { get; set; }

    public DietaryProperties? DietaryProperties { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public double PricePerServing { get; set; }

    public Credits? Credits { get; set; }

    public Scores? Scores { get; set; }
}

public class Instruction
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    public List<Step> Steps { get; set; } = new();
}

public class Step
{
    [Key]
    public int Id { get; set; }

    public int Number { get; set; }

    [Required]
    [MaxLength(2000)]
    public string StepText { get; set; } = string.Empty;

    public List<StepIngredient> Ingredients { get; set; } = new();

    public List<Equipment> Equipment { get; set; } = new();
}

public class StepIngredient
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Image { get; set; }
}

public class Equipment
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Image { get; set; }
}

public class DietaryProperties
{
    [Key]
    public int Id { get; set; }

    public bool LowFodmap { get; set; }
    public bool Vegetarian { get; set; }
    public bool Vegan { get; set; }
    public bool GlutenFree { get; set; }
    public bool DairyFree { get; set; }
    public bool Gaps { get; set; }
    public List<string> Diets { get; set; } = new();
}

public class Credits
{
    [Key]
    public int Id { get; set; }

    [MaxLength(100)]
    public string License { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string Text { get; set; } = string.Empty;

    [MaxLength(200)]
    public string SourceName { get; set; } = string.Empty;

    [MaxLength(500)]
    public string SourceUrl { get; set; } = string.Empty;
}

public class Scores
{
    [Key]
    public int Id { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public double MetaScore { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public double WeightWatcherSmartPoints { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public double HealthScore { get; set; }
} 