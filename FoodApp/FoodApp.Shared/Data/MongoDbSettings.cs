namespace FoodApp.Shared.Data;

public class MongoDbSettings
{
    public string ConnectionString { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = string.Empty;
    public string RecipesCollectionName { get; set; } = string.Empty;
} 