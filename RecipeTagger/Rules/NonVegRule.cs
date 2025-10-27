using RecipeTagger.Models;

namespace RecipeTagger.Rules;

public class NonVegRule : ITagRule
{
    public Tag GenerateTag()
    {
        return new Tag
        {
            Name = "NonVegetarian",
            Category = "Diet"
        };
    }

    public bool Matches(Recipe recipe)
    {
        var hasMeat = recipe.Ingredients.Any(ingredient => ingredient.ToLower() == "meat");
        return hasMeat;
    }

   
}
