using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using FoodApp.Shared.Services;

namespace FoodApp.Web.Pages
{
    public class RecipeController : Controller
    {
        private readonly IRecipeService _recipeService;

        public RecipeController(IRecipeService recipeService)
        {
            _recipeService = recipeService;
        }

        [HttpGet("test-connection")]
        public async Task<IActionResult> TestConnection()
        {
            try
            {
                // Get random recipes from database
                var recipes = await _recipeService.GetRandomRecipesAsync(3);
                return Ok(new { 
                    success = true, 
                    message = "Successfully connected to database",
                    recipeCount = recipes?.Count ?? 0,
                    recipes = recipes?.Select(r => new { r.Id, r.Title })
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { 
                    success = false, 
                    message = "Failed to connect to database",
                    error = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }
    }
} 