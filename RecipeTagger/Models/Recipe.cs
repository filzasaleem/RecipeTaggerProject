using System.Formats.Asn1;

namespace RecipeTagger.Models;

public class Recipe
{
    public string Name { get; set; } = string.Empty;
    public List<string> Ingredients { get; set; }
    public List<Tag> Tags { get; set; }

}

