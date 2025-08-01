using FoodApp.Shared.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FoodApp.Shared.Data;

// TODO: FUTURE ENHANCEMENT - Recipe Creation/Editing Feature
// This is a planned feature for later implementation. The goal is to allow users to:
// - Create new recipes with a user-friendly form
// - Edit existing recipes
// - Save recipes to user accounts
// - Share recipes with other users
// - Import recipes from external sources
// This feature is important and should not be erased - it's a core functionality for user engagement.

public static class DataSeeder
{
    public static async Task SeedDataAsync(FoodAppDbContext context, ILogger logger)
    {
        try
        {
            logger.LogInformation("Starting database seeding...");

            // Check if data already exists
            if (await context.Recipes.AnyAsync())
            {
                logger.LogInformation("Database already contains data, skipping seeding.");
                return;
            }

            var recipes = GetSampleRecipes();
            
            await context.Recipes.AddRangeAsync(recipes);
            await context.SaveChangesAsync();

            logger.LogInformation("Successfully seeded database with {Count} recipes", recipes.Count);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error seeding database");
            throw;
        }
    }

    private static List<Recipe> GetSampleRecipes()
    {
        return new List<Recipe>
        {
            new Recipe
            {
                Title = "Spaghetti Carbonara",
                Name = "Spaghetti Carbonara",
                Description = "A classic Italian pasta dish with eggs, cheese, pancetta, and black pepper.",
                ImageUrl = "https://images.unsplash.com/photo-1621996346565-e3dbc353d2e5?w=400",
                Servings = 4,
                CookTime = 20,
                PrepTime = 10,
                TotalTime = 30,
                Difficulty = "Medium",
                Category = "Pasta",
                Tags = new List<string> { "Italian", "Pasta", "Quick", "Dinner" },
                Cuisines = new List<string> { "Italian" },
                MealTypes = new List<string> { "Dinner", "Lunch" },
                Occasions = new List<string> { "Weeknight", "Date Night" },
                PricePerServing = 8.50,
                Ingredients = new List<Ingredient>
                {
                    new Ingredient { Name = "Spaghetti", Amount = 400, Unit = "g", Original = "400g spaghetti" },
                    new Ingredient { Name = "Pancetta", Amount = 150, Unit = "g", Original = "150g pancetta, cubed" },
                    new Ingredient { Name = "Eggs", Amount = 4, Unit = "large", Original = "4 large eggs" },
                    new Ingredient { Name = "Parmesan Cheese", Amount = 100, Unit = "g", Original = "100g grated parmesan cheese" },
                    new Ingredient { Name = "Black Pepper", Amount = 1, Unit = "tsp", Original = "1 tsp freshly ground black pepper" },
                    new Ingredient { Name = "Salt", Amount = 1, Unit = "tsp", Original = "1 tsp salt" }
                },
                Instructions = new List<Instruction>
                {
                    new Instruction
                    {
                        Name = "Main Instructions",
                        Steps = new List<Step>
                        {
                            new Step
                            {
                                Number = 1,
                                StepText = "Bring a large pot of salted water to boil and cook spaghetti according to package directions."
                            },
                            new Step
                            {
                                Number = 2,
                                StepText = "In a large skillet, cook pancetta over medium heat until crispy, about 5-7 minutes."
                            },
                            new Step
                            {
                                Number = 3,
                                StepText = "In a bowl, whisk together eggs, parmesan cheese, and black pepper."
                            },
                            new Step
                            {
                                Number = 4,
                                StepText = "Drain pasta, reserving 1 cup of pasta water. Add hot pasta to skillet with pancetta."
                            },
                            new Step
                            {
                                Number = 5,
                                StepText = "Remove skillet from heat and quickly stir in egg mixture, adding pasta water as needed to create a creamy sauce."
                            },
                            new Step
                            {
                                Number = 6,
                                StepText = "Serve immediately with extra parmesan cheese and black pepper."
                            }
                        }
                    }
                },
                NutritionalInfo = new NutritionalInfo
                {
                    Calories = 650,
                    Protein = 25,
                    Carbs = 75,
                    Fat = 28,
                    Fiber = 3,
                    Cholesterol = 200,
                    Sodium = 800,
                    Sugar = 2
                },
                DietaryProperties = new DietaryProperties
                {
                    Vegetarian = false,
                    Vegan = false,
                    GlutenFree = false,
                    DairyFree = false
                }
            },
            new Recipe
            {
                Title = "Chicken Stir Fry",
                Name = "Chicken Stir Fry",
                Description = "A quick and healthy stir fry with chicken, vegetables, and soy sauce.",
                ImageUrl = "https://images.unsplash.com/photo-1603133872878-684f208fb84b?w=400",
                Servings = 4,
                CookTime = 15,
                PrepTime = 15,
                TotalTime = 30,
                Difficulty = "Easy",
                Category = "Asian",
                Tags = new List<string> { "Asian", "Quick", "Healthy", "Dinner" },
                Cuisines = new List<string> { "Asian" },
                MealTypes = new List<string> { "Dinner", "Lunch" },
                Occasions = new List<string> { "Weeknight", "Healthy Eating" },
                PricePerServing = 12.00,
                Ingredients = new List<Ingredient>
                {
                    new Ingredient { Name = "Chicken Breast", Amount = 500, Unit = "g", Original = "500g chicken breast, sliced" },
                    new Ingredient { Name = "Broccoli", Amount = 300, Unit = "g", Original = "300g broccoli florets" },
                    new Ingredient { Name = "Bell Peppers", Amount = 2, Unit = "medium", Original = "2 medium bell peppers, sliced" },
                    new Ingredient { Name = "Soy Sauce", Amount = 60, Unit = "ml", Original = "60ml soy sauce" },
                    new Ingredient { Name = "Garlic", Amount = 4, Unit = "cloves", Original = "4 cloves garlic, minced" },
                    new Ingredient { Name = "Ginger", Amount = 1, Unit = "tbsp", Original = "1 tbsp fresh ginger, minced" },
                    new Ingredient { Name = "Vegetable Oil", Amount = 2, Unit = "tbsp", Original = "2 tbsp vegetable oil" }
                },
                Instructions = new List<Instruction>
                {
                    new Instruction
                    {
                        Name = "Main Instructions",
                        Steps = new List<Step>
                        {
                            new Step
                            {
                                Number = 1,
                                StepText = "Heat oil in a large wok or skillet over high heat."
                            },
                            new Step
                            {
                                Number = 2,
                                StepText = "Add chicken and stir fry until golden brown, about 5-7 minutes."
                            },
                            new Step
                            {
                                Number = 3,
                                StepText = "Add garlic and ginger, stir fry for 30 seconds until fragrant."
                            },
                            new Step
                            {
                                Number = 4,
                                StepText = "Add vegetables and stir fry for 3-4 minutes until crisp-tender."
                            },
                            new Step
                            {
                                Number = 5,
                                StepText = "Add soy sauce and stir fry for 1 minute to combine flavors."
                            },
                            new Step
                            {
                                Number = 6,
                                StepText = "Serve hot over rice or noodles."
                            }
                        }
                    }
                },
                NutritionalInfo = new NutritionalInfo
                {
                    Calories = 350,
                    Protein = 35,
                    Carbs = 15,
                    Fat = 18,
                    Fiber = 6,
                    Cholesterol = 85,
                    Sodium = 1200,
                    Sugar = 8
                },
                DietaryProperties = new DietaryProperties
                {
                    Vegetarian = false,
                    Vegan = false,
                    GlutenFree = false,
                    DairyFree = true
                }
            },
            new Recipe
            {
                Title = "Chocolate Chip Cookies",
                Name = "Chocolate Chip Cookies",
                Description = "Classic homemade chocolate chip cookies with a soft center and crispy edges.",
                ImageUrl = "https://images.unsplash.com/photo-1499636136210-6f4ee915583e?w=400",
                Servings = 24,
                CookTime = 12,
                PrepTime = 15,
                TotalTime = 27,
                Difficulty = "Easy",
                Category = "Dessert",
                Tags = new List<string> { "Dessert", "Baking", "Chocolate", "Cookies" },
                Cuisines = new List<string> { "American" },
                MealTypes = new List<string> { "Dessert", "Snack" },
                Occasions = new List<string> { "Party", "Holiday", "Weekend" },
                PricePerServing = 3.50,
                Ingredients = new List<Ingredient>
                {
                    new Ingredient { Name = "All-Purpose Flour", Amount = 250, Unit = "g", Original = "250g all-purpose flour" },
                    new Ingredient { Name = "Butter", Amount = 200, Unit = "g", Original = "200g unsalted butter, softened" },
                    new Ingredient { Name = "Brown Sugar", Amount = 150, Unit = "g", Original = "150g brown sugar" },
                    new Ingredient { Name = "White Sugar", Amount = 100, Unit = "g", Original = "100g white sugar" },
                    new Ingredient { Name = "Eggs", Amount = 2, Unit = "large", Original = "2 large eggs" },
                    new Ingredient { Name = "Vanilla Extract", Amount = 2, Unit = "tsp", Original = "2 tsp vanilla extract" },
                    new Ingredient { Name = "Chocolate Chips", Amount = 200, Unit = "g", Original = "200g chocolate chips" },
                    new Ingredient { Name = "Baking Soda", Amount = 1, Unit = "tsp", Original = "1 tsp baking soda" },
                    new Ingredient { Name = "Salt", Amount = 0.5, Unit = "tsp", Original = "1/2 tsp salt" }
                },
                Instructions = new List<Instruction>
                {
                    new Instruction
                    {
                        Name = "Main Instructions",
                        Steps = new List<Step>
                        {
                            new Step
                            {
                                Number = 1,
                                StepText = "Preheat oven to 375°F (190°C) and line baking sheets with parchment paper."
                            },
                            new Step
                            {
                                Number = 2,
                                StepText = "In a large bowl, cream together butter, brown sugar, and white sugar until light and fluffy."
                            },
                            new Step
                            {
                                Number = 3,
                                StepText = "Beat in eggs one at a time, then stir in vanilla extract."
                            },
                            new Step
                            {
                                Number = 4,
                                StepText = "In a separate bowl, whisk together flour, baking soda, and salt."
                            },
                            new Step
                            {
                                Number = 5,
                                StepText = "Gradually mix dry ingredients into wet ingredients until just combined."
                            },
                            new Step
                            {
                                Number = 6,
                                StepText = "Stir in chocolate chips."
                            },
                            new Step
                            {
                                Number = 7,
                                StepText = "Drop rounded tablespoons of dough onto prepared baking sheets, spacing 2 inches apart."
                            },
                            new Step
                            {
                                Number = 8,
                                StepText = "Bake for 10-12 minutes until edges are golden brown. Let cool on baking sheet for 5 minutes before transferring to wire rack."
                            }
                        }
                    }
                },
                NutritionalInfo = new NutritionalInfo
                {
                    Calories = 180,
                    Protein = 2,
                    Carbs = 22,
                    Fat = 9,
                    Fiber = 1,
                    Cholesterol = 30,
                    Sodium = 150,
                    Sugar = 15
                },
                DietaryProperties = new DietaryProperties
                {
                    Vegetarian = true,
                    Vegan = false,
                    GlutenFree = false,
                    DairyFree = false
                }
            },
            new Recipe
            {
                Title = "Greek Salad",
                Name = "Greek Salad",
                Description = "Fresh and healthy Greek salad with feta cheese, olives, and Mediterranean vegetables.",
                ImageUrl = "https://images.unsplash.com/photo-1540420773420-3366772f4999?w=400",
                Servings = 4,
                CookTime = 0,
                PrepTime = 15,
                TotalTime = 15,
                Difficulty = "Easy",
                Category = "Salad",
                Tags = new List<string> { "Mediterranean", "Healthy", "Vegetarian", "Quick" },
                Cuisines = new List<string> { "Greek", "Mediterranean" },
                MealTypes = new List<string> { "Lunch", "Dinner", "Side Dish" },
                Occasions = new List<string> { "Weeknight", "Healthy Eating", "Summer" },
                PricePerServing = 6.50,
                Ingredients = new List<Ingredient>
                {
                    new Ingredient { Name = "Cucumber", Amount = 1, Unit = "large", Original = "1 large cucumber, diced" },
                    new Ingredient { Name = "Tomatoes", Amount = 4, Unit = "medium", Original = "4 medium tomatoes, diced" },
                    new Ingredient { Name = "Red Onion", Amount = 1, Unit = "small", Original = "1 small red onion, thinly sliced" },
                    new Ingredient { Name = "Feta Cheese", Amount = 200, Unit = "g", Original = "200g feta cheese, crumbled" },
                    new Ingredient { Name = "Kalamata Olives", Amount = 100, Unit = "g", Original = "100g kalamata olives" },
                    new Ingredient { Name = "Olive Oil", Amount = 60, Unit = "ml", Original = "60ml extra virgin olive oil" },
                    new Ingredient { Name = "Lemon Juice", Amount = 30, Unit = "ml", Original = "30ml fresh lemon juice" },
                    new Ingredient { Name = "Oregano", Amount = 1, Unit = "tsp", Original = "1 tsp dried oregano" },
                    new Ingredient { Name = "Salt", Amount = 1, Unit = "tsp", Original = "1 tsp salt" },
                    new Ingredient { Name = "Black Pepper", Amount = 0.5, Unit = "tsp", Original = "1/2 tsp black pepper" }
                },
                Instructions = new List<Instruction>
                {
                    new Instruction
                    {
                        Name = "Main Instructions",
                        Steps = new List<Step>
                        {
                            new Step
                            {
                                Number = 1,
                                StepText = "In a large bowl, combine cucumber, tomatoes, and red onion."
                            },
                            new Step
                            {
                                Number = 2,
                                StepText = "Add feta cheese and olives to the bowl."
                            },
                            new Step
                            {
                                Number = 3,
                                StepText = "In a small bowl, whisk together olive oil, lemon juice, oregano, salt, and pepper."
                            },
                            new Step
                            {
                                Number = 4,
                                StepText = "Pour dressing over salad and gently toss to combine."
                            },
                            new Step
                            {
                                Number = 5,
                                StepText = "Serve immediately or refrigerate for up to 2 hours before serving."
                            }
                        }
                    }
                },
                NutritionalInfo = new NutritionalInfo
                {
                    Calories = 280,
                    Protein = 8,
                    Carbs = 12,
                    Fat = 24,
                    Fiber = 4,
                    Cholesterol = 25,
                    Sodium = 800,
                    Sugar = 6
                },
                DietaryProperties = new DietaryProperties
                {
                    Vegetarian = true,
                    Vegan = false,
                    GlutenFree = true,
                    DairyFree = false
                }
            },
            new Recipe
            {
                Title = "Beef Tacos",
                Name = "Beef Tacos",
                Description = "Authentic Mexican beef tacos with fresh toppings and homemade seasoning.",
                ImageUrl = "https://images.unsplash.com/photo-1565299585323-38d6b0865b47?w=400",
                Servings = 6,
                CookTime = 20,
                PrepTime = 15,
                TotalTime = 35,
                Difficulty = "Easy",
                Category = "Mexican",
                Tags = new List<string> { "Mexican", "Tacos", "Beef", "Quick" },
                Cuisines = new List<string> { "Mexican" },
                MealTypes = new List<string> { "Dinner", "Lunch" },
                Occasions = new List<string> { "Weeknight", "Party", "Family Dinner" },
                PricePerServing = 8.00,
                Ingredients = new List<Ingredient>
                {
                    new Ingredient { Name = "Ground Beef", Amount = 500, Unit = "g", Original = "500g lean ground beef" },
                    new Ingredient { Name = "Taco Seasoning", Amount = 1, Unit = "packet", Original = "1 packet taco seasoning" },
                    new Ingredient { Name = "Tortillas", Amount = 12, Unit = "corn", Original = "12 corn tortillas" },
                    new Ingredient { Name = "Lettuce", Amount = 1, Unit = "head", Original = "1 head lettuce, shredded" },
                    new Ingredient { Name = "Tomatoes", Amount = 2, Unit = "medium", Original = "2 medium tomatoes, diced" },
                    new Ingredient { Name = "Onion", Amount = 1, Unit = "medium", Original = "1 medium onion, diced" },
                    new Ingredient { Name = "Cheese", Amount = 200, Unit = "g", Original = "200g shredded cheese" },
                    new Ingredient { Name = "Sour Cream", Amount = 1, Unit = "cup", Original = "1 cup sour cream" },
                    new Ingredient { Name = "Salsa", Amount = 1, Unit = "cup", Original = "1 cup salsa" }
                },
                Instructions = new List<Instruction>
                {
                    new Instruction
                    {
                        Name = "Main Instructions",
                        Steps = new List<Step>
                        {
                            new Step
                            {
                                Number = 1,
                                StepText = "In a large skillet, brown the ground beef over medium heat until no longer pink."
                            },
                            new Step
                            {
                                Number = 2,
                                StepText = "Drain excess fat and add taco seasoning with water as directed on packet."
                            },
                            new Step
                            {
                                Number = 3,
                                StepText = "Simmer for 5 minutes until thickened."
                            },
                            new Step
                            {
                                Number = 4,
                                StepText = "Warm tortillas in a dry skillet or microwave."
                            },
                            new Step
                            {
                                Number = 5,
                                StepText = "Assemble tacos with beef, lettuce, tomatoes, onion, cheese, sour cream, and salsa."
                            }
                        }
                    }
                },
                NutritionalInfo = new NutritionalInfo
                {
                    Calories = 420,
                    Protein = 25,
                    Carbs = 35,
                    Fat = 22,
                    Fiber = 4,
                    Cholesterol = 65,
                    Sodium = 850,
                    Sugar = 3
                },
                DietaryProperties = new DietaryProperties
                {
                    Vegetarian = false,
                    Vegan = false,
                    GlutenFree = false,
                    DairyFree = false
                }
            },
            new Recipe
            {
                Title = "Vegetarian Pasta Primavera",
                Name = "Vegetarian Pasta Primavera",
                Description = "Colorful spring vegetables tossed with pasta in a light cream sauce.",
                ImageUrl = "https://images.unsplash.com/photo-1621996346565-e3dbc353d2e5?w=400",
                Servings = 4,
                CookTime = 15,
                PrepTime = 20,
                TotalTime = 35,
                Difficulty = "Medium",
                Category = "Pasta",
                Tags = new List<string> { "Vegetarian", "Pasta", "Spring", "Healthy" },
                Cuisines = new List<string> { "Italian" },
                MealTypes = new List<string> { "Dinner", "Lunch" },
                Occasions = new List<string> { "Weeknight", "Spring", "Healthy Eating" },
                PricePerServing = 7.50,
                Ingredients = new List<Ingredient>
                {
                    new Ingredient { Name = "Pasta", Amount = 400, Unit = "g", Original = "400g fettuccine or linguine" },
                    new Ingredient { Name = "Broccoli", Amount = 200, Unit = "g", Original = "200g broccoli florets" },
                    new Ingredient { Name = "Carrots", Amount = 2, Unit = "medium", Original = "2 medium carrots, julienned" },
                    new Ingredient { Name = "Bell Peppers", Amount = 2, Unit = "medium", Original = "2 medium bell peppers, sliced" },
                    new Ingredient { Name = "Zucchini", Amount = 1, Unit = "medium", Original = "1 medium zucchini, sliced" },
                    new Ingredient { Name = "Heavy Cream", Amount = 200, Unit = "ml", Original = "200ml heavy cream" },
                    new Ingredient { Name = "Parmesan Cheese", Amount = 100, Unit = "g", Original = "100g grated parmesan cheese" },
                    new Ingredient { Name = "Garlic", Amount = 4, Unit = "cloves", Original = "4 cloves garlic, minced" },
                    new Ingredient { Name = "Olive Oil", Amount = 2, Unit = "tbsp", Original = "2 tbsp olive oil" },
                    new Ingredient { Name = "Salt", Amount = 1, Unit = "tsp", Original = "1 tsp salt" },
                    new Ingredient { Name = "Black Pepper", Amount = 0.5, Unit = "tsp", Original = "1/2 tsp black pepper" }
                },
                Instructions = new List<Instruction>
                {
                    new Instruction
                    {
                        Name = "Main Instructions",
                        Steps = new List<Step>
                        {
                            new Step
                            {
                                Number = 1,
                                StepText = "Bring a large pot of salted water to boil and cook pasta according to package directions."
                            },
                            new Step
                            {
                                Number = 2,
                                StepText = "In a large skillet, heat olive oil over medium heat and sauté garlic until fragrant."
                            },
                            new Step
                            {
                                Number = 3,
                                StepText = "Add vegetables and cook until crisp-tender, about 5-7 minutes."
                            },
                            new Step
                            {
                                Number = 4,
                                StepText = "Add heavy cream and simmer for 2-3 minutes until slightly thickened."
                            },
                            new Step
                            {
                                Number = 5,
                                StepText = "Drain pasta and add to skillet with parmesan cheese, salt, and pepper."
                            },
                            new Step
                            {
                                Number = 6,
                                StepText = "Toss until well combined and serve immediately."
                            }
                        }
                    }
                },
                NutritionalInfo = new NutritionalInfo
                {
                    Calories = 480,
                    Protein = 18,
                    Carbs = 65,
                    Fat = 20,
                    Fiber = 6,
                    Cholesterol = 45,
                    Sodium = 600,
                    Sugar = 8
                },
                DietaryProperties = new DietaryProperties
                {
                    Vegetarian = true,
                    Vegan = false,
                    GlutenFree = false,
                    DairyFree = false
                }
            },
            new Recipe
            {
                Title = "Chicken Curry",
                Name = "Chicken Curry",
                Description = "Aromatic Indian chicken curry with rich spices and creamy coconut sauce.",
                ImageUrl = "https://images.unsplash.com/photo-1565557623262-b51c2513a641?w=400",
                Servings = 6,
                CookTime = 45,
                PrepTime = 20,
                TotalTime = 65,
                Difficulty = "Medium",
                Category = "Curry",
                Tags = new List<string> { "Indian", "Curry", "Spicy", "Dinner" },
                Cuisines = new List<string> { "Indian" },
                MealTypes = new List<string> { "Dinner" },
                Occasions = new List<string> { "Weekend", "Special Occasion", "Family Dinner" },
                PricePerServing = 10.50,
                Ingredients = new List<Ingredient>
                {
                    new Ingredient { Name = "Chicken Thighs", Amount = 800, Unit = "g", Original = "800g chicken thighs, cubed" },
                    new Ingredient { Name = "Onion", Amount = 2, Unit = "large", Original = "2 large onions, diced" },
                    new Ingredient { Name = "Garlic", Amount = 6, Unit = "cloves", Original = "6 cloves garlic, minced" },
                    new Ingredient { Name = "Ginger", Amount = 2, Unit = "tbsp", Original = "2 tbsp fresh ginger, minced" },
                    new Ingredient { Name = "Coconut Milk", Amount = 400, Unit = "ml", Original = "400ml coconut milk" },
                    new Ingredient { Name = "Tomato Paste", Amount = 2, Unit = "tbsp", Original = "2 tbsp tomato paste" },
                    new Ingredient { Name = "Curry Powder", Amount = 2, Unit = "tbsp", Original = "2 tbsp curry powder" },
                    new Ingredient { Name = "Turmeric", Amount = 1, Unit = "tsp", Original = "1 tsp turmeric" },
                    new Ingredient { Name = "Cumin", Amount = 1, Unit = "tsp", Original = "1 tsp cumin" },
                    new Ingredient { Name = "Coriander", Amount = 1, Unit = "tsp", Original = "1 tsp coriander" },
                    new Ingredient { Name = "Vegetable Oil", Amount = 3, Unit = "tbsp", Original = "3 tbsp vegetable oil" },
                    new Ingredient { Name = "Salt", Amount = 1, Unit = "tsp", Original = "1 tsp salt" }
                },
                Instructions = new List<Instruction>
                {
                    new Instruction
                    {
                        Name = "Main Instructions",
                        Steps = new List<Step>
                        {
                            new Step
                            {
                                Number = 1,
                                StepText = "Heat oil in a large pot over medium heat and sauté onions until golden brown."
                            },
                            new Step
                            {
                                Number = 2,
                                StepText = "Add garlic and ginger, cook for 2 minutes until fragrant."
                            },
                            new Step
                            {
                                Number = 3,
                                StepText = "Add chicken and cook until browned on all sides, about 5-7 minutes."
                            },
                            new Step
                            {
                                Number = 4,
                                StepText = "Stir in curry powder, turmeric, cumin, and coriander, cook for 1 minute."
                            },
                            new Step
                            {
                                Number = 5,
                                StepText = "Add coconut milk, tomato paste, and salt. Bring to a simmer."
                            },
                            new Step
                            {
                                Number = 6,
                                StepText = "Cover and simmer for 30-35 minutes until chicken is tender and sauce is thickened."
                            },
                            new Step
                            {
                                Number = 7,
                                StepText = "Serve hot with rice or naan bread."
                            }
                        }
                    }
                },
                NutritionalInfo = new NutritionalInfo
                {
                    Calories = 380,
                    Protein = 28,
                    Carbs = 12,
                    Fat = 26,
                    Fiber = 4,
                    Cholesterol = 95,
                    Sodium = 750,
                    Sugar = 6
                },
                DietaryProperties = new DietaryProperties
                {
                    Vegetarian = false,
                    Vegan = false,
                    GlutenFree = true,
                    DairyFree = true
                }
            },
            new Recipe
            {
                Title = "Quinoa Buddha Bowl",
                Name = "Quinoa Buddha Bowl",
                Description = "Nutritious and colorful Buddha bowl with quinoa, roasted vegetables, and tahini dressing.",
                ImageUrl = "https://images.unsplash.com/photo-1512621776951-a57141f2eefd?w=400",
                Servings = 4,
                CookTime = 25,
                PrepTime = 20,
                TotalTime = 45,
                Difficulty = "Easy",
                Category = "Bowl",
                Tags = new List<string> { "Vegan", "Healthy", "Bowl", "Quinoa" },
                Cuisines = new List<string> { "International" },
                MealTypes = new List<string> { "Lunch", "Dinner" },
                Occasions = new List<string> { "Healthy Eating", "Weeknight", "Meal Prep" },
                PricePerServing = 8.50,
                Ingredients = new List<Ingredient>
                {
                    new Ingredient { Name = "Quinoa", Amount = 200, Unit = "g", Original = "200g quinoa, rinsed" },
                    new Ingredient { Name = "Sweet Potato", Amount = 2, Unit = "medium", Original = "2 medium sweet potatoes, cubed" },
                    new Ingredient { Name = "Chickpeas", Amount = 400, Unit = "g", Original = "400g chickpeas, drained" },
                    new Ingredient { Name = "Kale", Amount = 200, Unit = "g", Original = "200g kale, chopped" },
                    new Ingredient { Name = "Avocado", Amount = 2, Unit = "medium", Original = "2 medium avocados, sliced" },
                    new Ingredient { Name = "Cherry Tomatoes", Amount = 200, Unit = "g", Original = "200g cherry tomatoes, halved" },
                    new Ingredient { Name = "Tahini", Amount = 60, Unit = "ml", Original = "60ml tahini" },
                    new Ingredient { Name = "Lemon Juice", Amount = 30, Unit = "ml", Original = "30ml fresh lemon juice" },
                    new Ingredient { Name = "Olive Oil", Amount = 2, Unit = "tbsp", Original = "2 tbsp olive oil" },
                    new Ingredient { Name = "Garlic", Amount = 2, Unit = "cloves", Original = "2 cloves garlic, minced" },
                    new Ingredient { Name = "Salt", Amount = 1, Unit = "tsp", Original = "1 tsp salt" },
                    new Ingredient { Name = "Black Pepper", Amount = 0.5, Unit = "tsp", Original = "1/2 tsp black pepper" }
                },
                Instructions = new List<Instruction>
                {
                    new Instruction
                    {
                        Name = "Main Instructions",
                        Steps = new List<Step>
                        {
                            new Step
                            {
                                Number = 1,
                                StepText = "Preheat oven to 400°F (200°C). Toss sweet potatoes and chickpeas with olive oil, salt, and pepper."
                            },
                            new Step
                            {
                                Number = 2,
                                StepText = "Roast vegetables for 20-25 minutes until golden and crispy."
                            },
                            new Step
                            {
                                Number = 3,
                                StepText = "Cook quinoa according to package directions, about 15 minutes."
                            },
                            new Step
                            {
                                Number = 4,
                                StepText = "In a small bowl, whisk together tahini, lemon juice, garlic, salt, and pepper for dressing."
                            },
                            new Step
                            {
                                Number = 5,
                                StepText = "Assemble bowls with quinoa, roasted vegetables, kale, avocado, and tomatoes."
                            },
                            new Step
                            {
                                Number = 6,
                                StepText = "Drizzle with tahini dressing and serve immediately."
                            }
                        }
                    }
                },
                NutritionalInfo = new NutritionalInfo
                {
                    Calories = 420,
                    Protein = 15,
                    Carbs = 45,
                    Fat = 22,
                    Fiber = 12,
                    Cholesterol = 0,
                    Sodium = 600,
                    Sugar = 8
                },
                DietaryProperties = new DietaryProperties
                {
                    Vegetarian = true,
                    Vegan = true,
                    GlutenFree = true,
                    DairyFree = true
                }
            },
            new Recipe
            {
                Title = "Salmon with Roasted Vegetables",
                Name = "Salmon with Roasted Vegetables",
                Description = "Healthy baked salmon fillet with colorful roasted vegetables and lemon herb butter.",
                ImageUrl = "https://images.unsplash.com/photo-1467003909585-2f8a72700288?w=400",
                Servings = 4,
                CookTime = 20,
                PrepTime = 15,
                TotalTime = 35,
                Difficulty = "Easy",
                Category = "Seafood",
                Tags = new List<string> { "Seafood", "Healthy", "Omega-3", "Dinner" },
                Cuisines = new List<string> { "International" },
                MealTypes = new List<string> { "Dinner" },
                Occasions = new List<string> { "Weeknight", "Healthy Eating", "Date Night" },
                PricePerServing = 15.00,
                Ingredients = new List<Ingredient>
                {
                    new Ingredient { Name = "Salmon Fillets", Amount = 600, Unit = "g", Original = "600g salmon fillets" },
                    new Ingredient { Name = "Asparagus", Amount = 300, Unit = "g", Original = "300g asparagus, trimmed" },
                    new Ingredient { Name = "Cherry Tomatoes", Amount = 200, Unit = "g", Original = "200g cherry tomatoes" },
                    new Ingredient { Name = "Lemon", Amount = 2, Unit = "medium", Original = "2 medium lemons, sliced" },
                    new Ingredient { Name = "Butter", Amount = 60, Unit = "g", Original = "60g butter, softened" },
                    new Ingredient { Name = "Dill", Amount = 2, Unit = "tbsp", Original = "2 tbsp fresh dill, chopped" },
                    new Ingredient { Name = "Garlic", Amount = 4, Unit = "cloves", Original = "4 cloves garlic, minced" },
                    new Ingredient { Name = "Olive Oil", Amount = 2, Unit = "tbsp", Original = "2 tbsp olive oil" },
                    new Ingredient { Name = "Salt", Amount = 1, Unit = "tsp", Original = "1 tsp salt" },
                    new Ingredient { Name = "Black Pepper", Amount = 0.5, Unit = "tsp", Original = "1/2 tsp black pepper" }
                },
                Instructions = new List<Instruction>
                {
                    new Instruction
                    {
                        Name = "Main Instructions",
                        Steps = new List<Step>
                        {
                            new Step
                            {
                                Number = 1,
                                StepText = "Preheat oven to 400°F (200°C). Line a baking sheet with parchment paper."
                            },
                            new Step
                            {
                                Number = 2,
                                StepText = "In a small bowl, mix butter, dill, garlic, salt, and pepper."
                            },
                            new Step
                            {
                                Number = 3,
                                StepText = "Place salmon fillets on baking sheet and spread herb butter over each fillet."
                            },
                            new Step
                            {
                                Number = 4,
                                StepText = "Arrange asparagus, tomatoes, and lemon slices around salmon."
                            },
                            new Step
                            {
                                Number = 5,
                                StepText = "Drizzle vegetables with olive oil and season with salt and pepper."
                            },
                            new Step
                            {
                                Number = 6,
                                StepText = "Bake for 15-20 minutes until salmon is cooked through and vegetables are tender."
                            },
                            new Step
                            {
                                Number = 7,
                                StepText = "Serve immediately with extra lemon wedges."
                            }
                        }
                    }
                },
                NutritionalInfo = new NutritionalInfo
                {
                    Calories = 380,
                    Protein = 35,
                    Carbs = 8,
                    Fat = 24,
                    Fiber = 4,
                    Cholesterol = 95,
                    Sodium = 650,
                    Sugar = 4
                },
                DietaryProperties = new DietaryProperties
                {
                    Vegetarian = false,
                    Vegan = false,
                    GlutenFree = true,
                    DairyFree = false
                }
            },
            new Recipe
            {
                Title = "Chocolate Lava Cake",
                Name = "Chocolate Lava Cake",
                Description = "Decadent individual chocolate cakes with molten centers, perfect for a romantic dessert.",
                ImageUrl = "https://images.unsplash.com/photo-1563805042-7684c019e1cb?w=400",
                Servings = 4,
                CookTime = 12,
                PrepTime = 15,
                TotalTime = 27,
                Difficulty = "Medium",
                Category = "Dessert",
                Tags = new List<string> { "Dessert", "Chocolate", "Romantic", "Baking" },
                Cuisines = new List<string> { "French" },
                MealTypes = new List<string> { "Dessert" },
                Occasions = new List<string> { "Date Night", "Special Occasion", "Holiday" },
                PricePerServing = 5.50,
                Ingredients = new List<Ingredient>
                {
                    new Ingredient { Name = "Dark Chocolate", Amount = 200, Unit = "g", Original = "200g dark chocolate, chopped" },
                    new Ingredient { Name = "Butter", Amount = 120, Unit = "g", Original = "120g unsalted butter" },
                    new Ingredient { Name = "Eggs", Amount = 4, Unit = "large", Original = "4 large eggs" },
                    new Ingredient { Name = "Egg Yolks", Amount = 2, Unit = "large", Original = "2 large egg yolks" },
                    new Ingredient { Name = "Powdered Sugar", Amount = 100, Unit = "g", Original = "100g powdered sugar" },
                    new Ingredient { Name = "All-Purpose Flour", Amount = 60, Unit = "g", Original = "60g all-purpose flour" },
                    new Ingredient { Name = "Vanilla Extract", Amount = 1, Unit = "tsp", Original = "1 tsp vanilla extract" },
                    new Ingredient { Name = "Salt", Amount = 0.25, Unit = "tsp", Original = "1/4 tsp salt" },
                    new Ingredient { Name = "Cocoa Powder", Amount = 2, Unit = "tbsp", Original = "2 tbsp cocoa powder for dusting" }
                },
                Instructions = new List<Instruction>
                {
                    new Instruction
                    {
                        Name = "Main Instructions",
                        Steps = new List<Step>
                        {
                            new Step
                            {
                                Number = 1,
                                StepText = "Preheat oven to 425°F (220°C). Grease 4 ramekins and dust with cocoa powder."
                            },
                            new Step
                            {
                                Number = 2,
                                StepText = "In a double boiler, melt chocolate and butter together until smooth."
                            },
                            new Step
                            {
                                Number = 3,
                                StepText = "In a large bowl, whisk together eggs, egg yolks, and vanilla extract."
                            },
                            new Step
                            {
                                Number = 4,
                                StepText = "Gradually whisk in melted chocolate mixture."
                            },
                            new Step
                            {
                                Number = 5,
                                StepText = "Sift in powdered sugar, flour, and salt, whisk until just combined."
                            },
                            new Step
                            {
                                Number = 6,
                                StepText = "Divide batter among prepared ramekins."
                            },
                            new Step
                            {
                                Number = 7,
                                StepText = "Bake for 10-12 minutes until edges are set but centers are still soft."
                            },
                            new Step
                            {
                                Number = 8,
                                StepText = "Let stand for 1 minute, then invert onto plates and serve immediately."
                            }
                        }
                    }
                },
                NutritionalInfo = new NutritionalInfo
                {
                    Calories = 420,
                    Protein = 8,
                    Carbs = 35,
                    Fat = 28,
                    Fiber = 3,
                    Cholesterol = 180,
                    Sodium = 200,
                    Sugar = 25
                },
                DietaryProperties = new DietaryProperties
                {
                    Vegetarian = true,
                    Vegan = false,
                    GlutenFree = false,
                    DairyFree = false
                }
            }
        };
    }
} 