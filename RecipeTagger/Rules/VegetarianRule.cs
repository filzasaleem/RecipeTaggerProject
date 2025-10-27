using RecipeTagger.Models;

namespace RecipeTagger.Rules;

public class VegetarianRule : ITagRule
{
    public Tag GenerateTag()
    {
        return new Tag
        {
            Name = "Vegetarian",
            Category = "Diet"
        };
    }

    public bool Matches(Recipe recipe)
    {
        string[] nonVegIng = { "chicken", "lab", "fish", "pork", "meat" };
        var hasMeat = recipe.Ingredients.Any(i => nonVegIng.Contains(i.ToLower()));
        return !hasMeat;
    }

   
}
