using System.ComponentModel.DataAnnotations;

namespace FoodApp.Shared.Models;

public class RecipeFilter
{
    public string? SearchTerm { get; set; }
    public string? Category { get; set; }
    public string? Cuisine { get; set; }
    public string? MealType { get; set; }
    public string? Difficulty { get; set; }
    public int? MaxCookTime { get; set; }
    public int? MaxPrepTime { get; set; }
    public double? MaxPricePerServing { get; set; }
    public double? MinCalories { get; set; }
    public double? MaxCalories { get; set; }
    public bool? Vegetarian { get; set; }
    public bool? Vegan { get; set; }
    public bool? GlutenFree { get; set; }
    public bool? DairyFree { get; set; }
    public List<string>? Tags { get; set; }
    public List<string>? Occasions { get; set; }
    public string? SortBy { get; set; } // "name", "cookTime", "prepTime", "price", "calories"
    public bool SortDescending { get; set; } = false;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
} 