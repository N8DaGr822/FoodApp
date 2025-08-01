# FoodApp 🍽️

A comprehensive recipe management application built with .NET 9.0, featuring both web and mobile interfaces.

## 🚀 Features

### Core Functionality
- **Recipe Management**: Browse, search, and filter recipes with advanced criteria
- **Rich Data Model**: Comprehensive recipe data including ingredients, instructions, nutritional info, and dietary properties
- **Advanced Search**: Filter by category, cuisine, meal type, difficulty, time, price, calories, and dietary preferences
- **Responsive Design**: Modern UI built with Bootstrap for optimal viewing on all devices

### Technical Stack
- **.NET 9.0**: Latest .NET framework
- **Blazor Server**: Interactive web application
- **.NET MAUI**: Cross-platform mobile development (Android, iOS, Windows, macOS)
- **Entity Framework Core**: ORM with SQLite database
- **MongoDB**: External data source (configured but not actively used)
- **Spoonacular API**: External recipe API integration

## 🏗️ Architecture

The solution is structured into three main projects:

### FoodApp.Shared
- **Models**: Complete recipe data model with nested classes
- **Services**: Business logic and data access layer
- **Data**: Entity Framework DbContext and data seeding
- **Configuration**: MongoDB settings and external API configurations

### FoodApp.Web
- **Blazor Server Application**: Interactive web interface
- **Components**: Reusable UI components
- **Pages**: Recipe browsing, search, and filtering
- **Services**: Dependency injection and configuration

### FoodApp
- **.NET MAUI Application**: Cross-platform mobile app
- **BlazorWebView**: Web content in native mobile container
- **Platform-specific**: Android, iOS, Windows, macOS support

## 📊 Data Model

The application features a comprehensive recipe data model including:

- **Recipe**: Core recipe information (title, description, timing, etc.)
- **Ingredient**: Detailed ingredient data with measurements
- **Instruction**: Step-by-step cooking instructions
- **NutritionalInfo**: Complete nutritional breakdown
- **DietaryProperties**: Dietary restrictions and preferences
- **Credits**: Attribution and licensing information
- **Scores**: Recipe ratings and health scores

## 🔍 Search & Filtering

Advanced search capabilities include:
- **Text Search**: Search by recipe name, ingredients, or description
- **Category Filtering**: Filter by recipe categories
- **Cuisine Filtering**: Filter by world cuisines
- **Meal Type**: Filter by breakfast, lunch, dinner, snacks
- **Difficulty Level**: Easy, Medium, Hard
- **Time Constraints**: Filter by maximum cook/prep time
- **Price Range**: Filter by cost per serving
- **Calorie Range**: Filter by nutritional content
- **Dietary Preferences**: Vegetarian, Vegan, Gluten-Free, Dairy-Free
- **Sorting Options**: Name, cook time, prep time, price, calories

## 🛠️ Setup Instructions

### Prerequisites
- .NET 9.0 SDK
- Visual Studio 2022 or VS Code
- Git

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/FoodApp.git
   cd FoodApp
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Run the web application**
   ```bash
   cd FoodApp
   dotnet run --project FoodApp.Web
   ```

4. **Access the application**
   - Web: Navigate to `https://localhost:5001` or `http://localhost:5000`
   - Mobile: Use Visual Studio to deploy to your preferred platform

### Database Setup

The application uses SQLite for local data storage. The database is automatically created and seeded with sample data on first run.

Sample data includes 10 diverse recipes:
- Classic Margherita Pizza
- Spicy Chicken Tacos
- Greek Salad
- Beef Tacos
- Vegetarian Pasta Primavera
- Chicken Curry
- Quinoa Buddha Bowl
- Salmon with Roasted Vegetables
- Chocolate Lava Cake

## 🚧 Planned Features

### High Priority
- **MongoDB Integration**: Complete external data source integration
- **User Authentication**: ASP.NET Core Identity implementation
- **Recipe Detail Pages**: Individual recipe viewing with full details

### Future Enhancements
- **Recipe Creation/Editing**: User-friendly forms for creating and editing recipes
- **User Accounts**: Personal recipe collections and favorites
- **Recipe Sharing**: Social features for sharing recipes
- **Mobile-Specific Features**: Offline support, camera integration, voice commands
- **API Integration**: Enhanced external recipe API usage

## 📱 Mobile Features

The .NET MAUI application provides:
- **Cross-platform Support**: Android, iOS, Windows, macOS
- **Native Performance**: Optimized for each platform
- **Blazor Integration**: Web content in native containers
- **Responsive Design**: Adaptive layouts for different screen sizes

## 🔧 Development

### Project Structure
```
FoodApp/
├── FoodApp.sln
├── FoodApp/
│   ├── FoodApp.Web/          # Blazor Server application
│   ├── FoodApp.Shared/       # Shared models and services
│   └── FoodApp/              # .NET MAUI mobile application
├── .gitignore
└── README.md
```

### Key Files
- `FoodApp.Shared/Models/Recipe.cs`: Complete data model
- `FoodApp.Shared/Data/FoodAppDbContext.cs`: Entity Framework configuration
- `FoodApp.Shared/Services/RecipeService.cs`: Business logic and filtering
- `FoodApp.Web/Components/Pages/Search.razor`: Advanced search interface
- `FoodApp.Web/Program.cs`: Application startup and configuration

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🙏 Acknowledgments

- **Spoonacular API**: For external recipe data
- **Bootstrap**: For responsive UI components
- **.NET Community**: For excellent documentation and support

---

**Note**: This is a work in progress. Some features are planned for future implementation. See the TODO comments in the code for specific enhancement plans. 