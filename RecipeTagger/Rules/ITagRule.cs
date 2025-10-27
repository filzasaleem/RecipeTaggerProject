using RecipeTagger.Models;

namespace RecipeTagger.Rules;

public interface ITagRule
{
    public bool Matches(Recipe recipe);
    public Tag GenerateTag();
}
