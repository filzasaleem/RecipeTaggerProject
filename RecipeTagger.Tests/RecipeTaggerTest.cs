using RecipeTagger.Core;
using RecipeTagger.Models;

namespace RecipeTagger.Tests;

public class RecipeTaggerTest
{
    private RecipeTagger.Core.RecipeTagger _tagger;

    public RecipeTaggerTest()
    {
        _tagger  = new TaggerBuilder().AddDefaultRules().Build();
    }
    [Fact]

    public void HighProteinRule_Should_Tag_Recipe_With_Chicken()
    {
        // Given
        var recipe = new Recipe
        {
            Name = "Chicken Salad",
            Ingredients = new List<string> { "chicken", "lettuce", "tomato" }
        };
        var taggedRecipe = _tagger.TagRecipes(new List<Recipe> { recipe });
           Assert.Contains(recipe.Tags, t => t.Name == "NonVegetarian");


    }
}
