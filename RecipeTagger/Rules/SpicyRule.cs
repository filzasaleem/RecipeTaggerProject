using RecipeTagger.Models;

namespace RecipeTagger.Rules;

public class SpicyRule : ITagRule
{
    public Tag GenerateTag()
    {
        return new Tag
        {
            Name = "Spicy",
            Category = "Flavor"
        };
    }

    public bool Matches(Recipe recipe)
    {
        var IsSpicy = recipe.Ingredients.Any(ingredient => ingredient.ToLower() == "chilli" || ingredient.ToLower() == "black pepper");
        return IsSpicy;
    }
}
