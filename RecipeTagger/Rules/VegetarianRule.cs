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
        var hasMeat = recipe.Ingredients.Any(ingredient => ingredient.ToLower() == "meat");
        return !hasMeat;
    }

   
}
