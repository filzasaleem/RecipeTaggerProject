// See https://aka.ms/new-console-template for more information
using RecipeTagger.Core;
using RecipeTagger.Models;

Console.WriteLine("Hello, World!");

var tagger = new TaggerBuilder().AddDefaultRules().Build();

var recipes = new List<Recipe>
{
    new Recipe
    {
        Name = "Veggie Curry",
        Ingredients = new List<string> { "carrot", "potato", "onion", "garlic", "tomato", "spinach" }
    },
    new Recipe
    {
        Name = "Chicken Salad",
        Ingredients = new List<string> { "chicken", "lettuce", "tomato", "cucumber", "olive oil" }
    },
   
    new Recipe
    {
        Name = "Beef Stir Fry",
        Ingredients = new List<string> { "beef", "broccoli", "soy sauce", "garlic", "ginger" }
    },
    new Recipe
    {
        Name = "Pancakes",
        Ingredients = new List<string> { "flour", "milk", "eggs", "sugar", "butter" }
    },

};
var taggedRecipies = tagger.TagRecipes(recipes);
foreach (var recipe in taggedRecipies)
{
    Console.WriteLine(recipe.Name);
    Console.WriteLine(string.Join(", ", recipe.Tags.Select(t => t.Name)));
}

  
