
using HireFlow.Domain.Services;

namespace HireFlow.UnitTests.Domain;

public class SkillNormaliserTests
{
    private readonly SkillNormaliser _normaliser = new();

    [Theory]
    [InlineData("React", "React")]
    [InlineData("react", "React")]
    [InlineData("REACTJS", "React")]
    [InlineData("React.js", "React")]
    [InlineData("C#", "C#")]
    [InlineData("csharp", "C#")]
    [InlineData("JavaScript", "JavaScript")]
    [InlineData("js", "JavaScript")]
    [InlineData("TypeScript", "TypeScript")]
    [InlineData("ts", "TypeScript")]
    [InlineData("Node.js", "Node.js")]
    [InlineData("nodejs", "Node.js")]
    [InlineData("NodeJS", "Node.js")]
    [InlineData("React JS", "React")]
    public void Normalise_KnownSkill_ReturnsStandardName(
        string input,
        string expected)
    {
        // Act
        var result = _normaliser.Normalise(input);

        // Assert
        Assert.Equal(expected, result.StandardName);
    }

    [Fact]
    public void Normalise_UnknownSkill_PreservesTrimmedName()
    {
        // Arrange
        string input = "  Angular  ";

        // Act
        var result = _normaliser.Normalise(input);

        // Assert
        Assert.Equal("Angular", result.StandardName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Normalise_EmptySkill_ThrowsException(string input)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => _normaliser.Normalise(input));
    }
}
