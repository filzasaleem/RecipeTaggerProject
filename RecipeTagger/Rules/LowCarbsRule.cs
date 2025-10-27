using RecipeTagger.Models;
using RecipeTagger.Rules;

public class LowCarbRule : ITagRule
{
    public Tag GenerateTag()
    {
        return new Tag
        {
            Name = "LowCarb",
            Category = "Diet"
        };
    }

    public bool Matches(Recipe recipe)
    {
        string[] highCarbIngredients = { "rice", "pasta", "bread", "potatoes", "flour", "sugar" };
        return !recipe.Ingredients.Any(i => highCarbIngredients.Contains(i.ToLower()));
    }
}
