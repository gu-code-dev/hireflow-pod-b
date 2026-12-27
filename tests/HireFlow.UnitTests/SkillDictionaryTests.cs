using HireFlow.Domain.Skills;

namespace HireFlow.UnitTests;

public class SkillDictionaryTests
{
    private static SkillDictionary CreateDictionary()
    {
        var skills = new Dictionary<string, string>
        {
            ["ML"] = "machine learning",
            ["machine-learning"] = "machine learning",
            ["JS"] = "javascript",
            ["C Sharp"] = "c#",
            ["React"] = "react"
        };

        return new SkillDictionary(skills);
    }

    [Theory]
    [InlineData("ML", "machine learning")]
    [InlineData("machine-learning", "machine learning")]
    [InlineData("JS", "javascript")]
    [InlineData("C Sharp", "c#")]
    [InlineData("React", "react")]
    public void Normalize_ShouldReturnCanonicalSkill(
        string input, string expected)
    {
        var dictionary = CreateDictionary();

        var result = dictionary.Normalize(input);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void Normalize_ShouldIgnoreCase()
    {
        var dictionary = CreateDictionary();

        Assert.Equal("javascript", dictionary.Normalize("JS"));
        Assert.Equal("javascript", dictionary.Normalize("js"));
    }

    [Fact]
    public void Normalize_ShouldHandleUnknownSkill()
    {
        var dictionary = CreateDictionary();

        Assert.Equal("python", dictionary.Normalize("Python"));
    }

    [Fact]
    public void Normalize_ShouldHandleEmptyInput()
    {
        var dictionary = CreateDictionary();

        Assert.Equal(string.Empty, dictionary.Normalize(""));
    }

    [Fact]
    public void Constructor_ShouldIgnoreEmptyMappings()
    {
        var skills = new Dictionary<string, string>
        {
            [""] = "javascript",
            ["JS"] = "",
            ["ML"] = "machine learning"
        };

        var dictionary = new SkillDictionary(skills);

        Assert.Equal("machine learning", dictionary.Normalize("ML"));
        Assert.Equal("js", dictionary.Normalize("JS"));
    }
}