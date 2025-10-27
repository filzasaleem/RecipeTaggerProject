using RecipeTagger.Rules;

namespace RecipeTagger.Core;

public class TaggerBuilder
{

    private List<ITagRule> _rules;

    public TaggerBuilder()
    {
        _rules = new List<ITagRule>();
    }

    public  TaggerBuilder AddDefaultRules()
    {
        _rules.Add(new VegetarianRule());
        _rules.Add(new DessertRule());
        _rules.Add(new NonVegRule());
        return this;

    }
    public  TaggerBuilder AddCustomRules(ITagRule customRule)
    {
        _rules.Add(customRule);
        return this;
    }
    public RecipeTagger Build()
    {
        return new RecipeTagger(_rules);
    }
    
}

