using RecipeTagger.Models;
using RecipeTagger.Rules;

namespace RecipeTagger.Core;

public class RecipeTagger
{
    private  List<ITagRule> _rules;

    public RecipeTagger(List<ITagRule> rules)
    {
        _rules = rules;
    }
    public List<Recipe> TagRecipes(List<Recipe> recipes)
    {
        var TaggedRecipes = new List<Recipe>();
        foreach (var recipe in recipes)
        {
            var tag = _rules.Where(rule => rule.Matches(recipe))
                            .Select(rule => rule.GenerateTag())
                            .DistinctBy(t => t.Name)
                            .ToList();
            recipe.Tags = tag;
            TaggedRecipes.Add(recipe);
        }
        return TaggedRecipes;
        
    }
}
