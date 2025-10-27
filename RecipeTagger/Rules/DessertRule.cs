using RecipeTagger.Models;

namespace RecipeTagger.Rules;

public class DessertRule : ITagRule
{
    public Tag GenerateTag()
    {
         return new Tag
        {
            Name = "Dessert",
            Category = "Meal Type"
        };
    }

    public bool Matches(Recipe recipe)
    {
        string[] desertIngredients = ["sugar", "chocolate", "honey", "flour", "egss"];
        return recipe.Ingredients.Any(ingrediant => desertIngredients.Contains(ingrediant.ToLower()));
    }
}
