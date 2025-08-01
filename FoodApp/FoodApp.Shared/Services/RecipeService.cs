using FoodApp.Shared.Data;
using FoodApp.Shared.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FoodApp.Shared.Services;

public interface IRecipeService
{
    Task<List<Recipe>> GetAllRecipesAsync();
    Task<Recipe?> GetRecipeByIdAsync(int id);
    Task<Recipe> CreateRecipeAsync(Recipe recipe);
    Task<Recipe> UpdateRecipeAsync(Recipe recipe);
    Task DeleteRecipeAsync(int id);
    Task<List<Recipe>> SearchRecipesAsync(string searchTerm);
    Task<List<Recipe>> GetRandomRecipesAsync(int count = 10);
    Task<List<Recipe>> FilterRecipesAsync(RecipeFilter filter);
    Task<List<string>> GetAllCuisinesAsync();
    Task<List<string>> GetAllCategoriesAsync();
    Task<List<string>> GetAllMealTypesAsync();
}

public class RecipeService : IRecipeService
{
    private readonly FoodAppDbContext _context;
    private readonly ILogger<RecipeService> _logger;

    public RecipeService(FoodAppDbContext context, ILogger<RecipeService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<Recipe>> GetAllRecipesAsync()
    {
        try
        {
            _logger.LogInformation("Retrieving all recipes from database");
            
            var recipes = await _context.Recipes
                .Include(r => r.Ingredients)
                .Include(r => r.Instructions)
                    .ThenInclude(i => i.Steps)
                        .ThenInclude(s => s.Ingredients)
                .Include(r => r.Instructions)
                    .ThenInclude(i => i.Steps)
                        .ThenInclude(s => s.Equipment)
                .Include(r => r.NutritionalInfo)
                .Include(r => r.DietaryProperties)
                .Include(r => r.Credits)
                .Include(r => r.Scores)
                .ToListAsync();

            _logger.LogInformation("Successfully retrieved {Count} recipes from database", recipes.Count);
            return recipes;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving recipes from database");
            throw new Exception("Failed to retrieve recipes. Please try again later.", ex);
        }
    }

    public async Task<Recipe?> GetRecipeByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("Retrieving recipe with ID {Id} from database", id);
            
            var recipe = await _context.Recipes
                .Include(r => r.Ingredients)
                .Include(r => r.Instructions)
                    .ThenInclude(i => i.Steps)
                        .ThenInclude(s => s.Ingredients)
                .Include(r => r.Instructions)
                    .ThenInclude(i => i.Steps)
                        .ThenInclude(s => s.Equipment)
                .Include(r => r.NutritionalInfo)
                .Include(r => r.DietaryProperties)
                .Include(r => r.Credits)
                .Include(r => r.Scores)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (recipe == null)
            {
                _logger.LogWarning("Recipe with ID {Id} not found in database", id);
            }
            else
            {
                _logger.LogInformation("Successfully retrieved recipe with ID {Id} from database", id);
            }
            
            return recipe;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving recipe {Id} from database", id);
            throw new Exception($"Failed to retrieve recipe {id}. Please try again later.", ex);
        }
    }

    public async Task<Recipe> CreateRecipeAsync(Recipe recipe)
    {
        try
        {
            _logger.LogInformation("Creating new recipe: {Title}", recipe.Title);
            
            _context.Recipes.Add(recipe);
            await _context.SaveChangesAsync();
            
            _logger.LogInformation("Successfully created recipe with ID {Id}", recipe.Id);
            return recipe;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating recipe: {Title}", recipe.Title);
            throw new Exception("Failed to create recipe. Please try again later.", ex);
        }
    }

    public async Task<Recipe> UpdateRecipeAsync(Recipe recipe)
    {
        try
        {
            _logger.LogInformation("Updating recipe with ID {Id}", recipe.Id);
            
            _context.Recipes.Update(recipe);
            await _context.SaveChangesAsync();
            
            _logger.LogInformation("Successfully updated recipe with ID {Id}", recipe.Id);
            return recipe;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating recipe {Id}", recipe.Id);
            throw new Exception($"Failed to update recipe {recipe.Id}. Please try again later.", ex);
        }
    }

    public async Task DeleteRecipeAsync(int id)
    {
        try
        {
            _logger.LogInformation("Deleting recipe with ID {Id}", id);
            
            var recipe = await _context.Recipes.FindAsync(id);
            if (recipe == null)
            {
                _logger.LogWarning("Recipe with ID {Id} not found for deletion", id);
                return;
            }
            
            _context.Recipes.Remove(recipe);
            await _context.SaveChangesAsync();
            
            _logger.LogInformation("Successfully deleted recipe with ID {Id}", id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting recipe {Id}", id);
            throw new Exception($"Failed to delete recipe {id}. Please try again later.", ex);
        }
    }

    public async Task<List<Recipe>> SearchRecipesAsync(string searchTerm)
    {
        try
        {
            _logger.LogInformation("Searching recipes with term: {SearchTerm}", searchTerm);
            
            var recipes = await _context.Recipes
                .Include(r => r.Ingredients)
                .Include(r => r.NutritionalInfo)
                .Where(r => r.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                           r.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                           r.Ingredients.Any(i => i.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)))
                .ToListAsync();
            
            _logger.LogInformation("Found {Count} recipes matching search term: {SearchTerm}", recipes.Count, searchTerm);
            return recipes;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching recipes with term: {SearchTerm}", searchTerm);
            throw new Exception("Failed to search recipes. Please try again later.", ex);
        }
    }

    public async Task<List<Recipe>> GetRandomRecipesAsync(int count = 10)
    {
        try
        {
            _logger.LogInformation("Getting {Count} random recipes from database", count);
            
            var recipes = await _context.Recipes
                .Include(r => r.Ingredients)
                .Include(r => r.NutritionalInfo)
                .OrderBy(r => Guid.NewGuid()) // Random ordering
                .Take(count)
                .ToListAsync();
            
            _logger.LogInformation("Successfully retrieved {Count} random recipes from database", recipes.Count);
            return recipes;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting random recipes from database");
            throw new Exception("Failed to get random recipes. Please try again later.", ex);
        }
    }

    public async Task<List<Recipe>> FilterRecipesAsync(RecipeFilter filter)
    {
        try
        {
            _logger.LogInformation("Filtering recipes with filter: {@Filter}", filter);
            
            var query = _context.Recipes
                .Include(r => r.Ingredients)
                .Include(r => r.NutritionalInfo)
                .Include(r => r.DietaryProperties)
                .AsQueryable();

            // Apply search term filter
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                query = query.Where(r => r.Title.Contains(filter.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                                       r.Description.Contains(filter.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                                       r.Ingredients.Any(i => i.Name.Contains(filter.SearchTerm, StringComparison.OrdinalIgnoreCase)));
            }

            // Apply category filter
            if (!string.IsNullOrWhiteSpace(filter.Category))
            {
                query = query.Where(r => r.Category == filter.Category);
            }

            // Apply cuisine filter
            if (!string.IsNullOrWhiteSpace(filter.Cuisine))
            {
                query = query.Where(r => r.Cuisines.Contains(filter.Cuisine));
            }

            // Apply meal type filter
            if (!string.IsNullOrWhiteSpace(filter.MealType))
            {
                query = query.Where(r => r.MealTypes.Contains(filter.MealType));
            }

            // Apply difficulty filter
            if (!string.IsNullOrWhiteSpace(filter.Difficulty))
            {
                query = query.Where(r => r.Difficulty == filter.Difficulty);
            }

            // Apply time filters
            if (filter.MaxCookTime.HasValue)
            {
                query = query.Where(r => r.CookTime <= filter.MaxCookTime.Value);
            }

            if (filter.MaxPrepTime.HasValue)
            {
                query = query.Where(r => r.PrepTime <= filter.MaxPrepTime.Value);
            }

            // Apply price filter
            if (filter.MaxPricePerServing.HasValue)
            {
                query = query.Where(r => r.PricePerServing <= filter.MaxPricePerServing.Value);
            }

            // Apply calorie filters
            if (filter.MinCalories.HasValue)
            {
                query = query.Where(r => r.NutritionalInfo != null && r.NutritionalInfo.Calories >= filter.MinCalories.Value);
            }

            if (filter.MaxCalories.HasValue)
            {
                query = query.Where(r => r.NutritionalInfo != null && r.NutritionalInfo.Calories <= filter.MaxCalories.Value);
            }

            // Apply dietary filters
            if (filter.Vegetarian.HasValue)
            {
                query = query.Where(r => r.DietaryProperties != null && r.DietaryProperties.Vegetarian == filter.Vegetarian.Value);
            }

            if (filter.Vegan.HasValue)
            {
                query = query.Where(r => r.DietaryProperties != null && r.DietaryProperties.Vegan == filter.Vegan.Value);
            }

            if (filter.GlutenFree.HasValue)
            {
                query = query.Where(r => r.DietaryProperties != null && r.DietaryProperties.GlutenFree == filter.GlutenFree.Value);
            }

            if (filter.DairyFree.HasValue)
            {
                query = query.Where(r => r.DietaryProperties != null && r.DietaryProperties.DairyFree == filter.DairyFree.Value);
            }

            // Apply tags filter
            if (filter.Tags != null && filter.Tags.Any())
            {
                query = query.Where(r => r.Tags.Any(t => filter.Tags.Contains(t)));
            }

            // Apply occasions filter
            if (filter.Occasions != null && filter.Occasions.Any())
            {
                query = query.Where(r => r.Occasions.Any(o => filter.Occasions.Contains(o)));
            }

            // Apply sorting
            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                query = filter.SortBy.ToLower() switch
                {
                    "name" => filter.SortDescending ? query.OrderByDescending(r => r.Title) : query.OrderBy(r => r.Title),
                    "cooktime" => filter.SortDescending ? query.OrderByDescending(r => r.CookTime) : query.OrderBy(r => r.CookTime),
                    "preptime" => filter.SortDescending ? query.OrderByDescending(r => r.PrepTime) : query.OrderBy(r => r.PrepTime),
                    "price" => filter.SortDescending ? query.OrderByDescending(r => r.PricePerServing) : query.OrderBy(r => r.PricePerServing),
                    "calories" => filter.SortDescending ? query.OrderByDescending(r => r.NutritionalInfo.Calories) : query.OrderBy(r => r.NutritionalInfo.Calories),
                    _ => query.OrderBy(r => r.Title)
                };
            }
            else
            {
                query = query.OrderBy(r => r.Title);
            }

            // Apply pagination
            var recipes = await query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();

            _logger.LogInformation("Found {Count} recipes matching filter criteria", recipes.Count);
            return recipes;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error filtering recipes with filter: {@Filter}", filter);
            throw new Exception("Failed to filter recipes. Please try again later.", ex);
        }
    }

    public async Task<List<string>> GetAllCuisinesAsync()
    {
        try
        {
            var cuisines = await _context.Recipes
                .SelectMany(r => r.Cuisines)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            return cuisines;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving cuisines from database");
            throw new Exception("Failed to retrieve cuisines. Please try again later.", ex);
        }
    }

    public async Task<List<string>> GetAllCategoriesAsync()
    {
        try
        {
            var categories = await _context.Recipes
                .Select(r => r.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            return categories;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving categories from database");
            throw new Exception("Failed to retrieve categories. Please try again later.", ex);
        }
    }

    public async Task<List<string>> GetAllMealTypesAsync()
    {
        try
        {
            var mealTypes = await _context.Recipes
                .SelectMany(r => r.MealTypes)
                .Distinct()
                .OrderBy(m => m)
                .ToListAsync();

            return mealTypes;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving meal types from database");
            throw new Exception("Failed to retrieve meal types. Please try again later.", ex);
        }
    }
} 