using RecipeTagger.Models;
using RecipeTagger.Rules;

public class HighProteinRule : ITagRule
{
    public Tag GenerateTag()
    {
        return new Tag
        {
            Name = "HighProtein",
            Category = "Diet"
        };
    }

    public bool Matches(Recipe recipe)
    {
        string[] proteinIngredients = { "meat", "chicken", "fish", "eggs", "tofu", "beans" };
        return recipe.Ingredients.Any(i => proteinIngredients.Contains(i.ToLower()));
    }
}
