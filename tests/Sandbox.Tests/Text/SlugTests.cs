using Sandbox.Text;

namespace Sandbox.Tests.Text;

public class SlugTests
{
    [Theory]
    [InlineData("Hello, World!", "hello-world")]
    [InlineData("  Ada   Lovelace  ", "ada-lovelace")]
    [InlineData("Crème brûlée", "creme-brulee")]
    [InlineData("C# & .NET 10", "c-net-10")]
    public void MakesTheSpecsSlugs(string text, string expected) => Assert.Equal(expected, Slug.From(text));

    [Theory]
    [InlineData("ÉCOLE Été", "ecole-ete")]
    [InlineData("--already_a--slug--", "already-a-slug")]
    [InlineData("Café", "cafe")]
    [InlineData("Café", "cafe")]
    [InlineData("Straße", "stra-e")]
    [InlineData("Smørrebrød", "sm-rrebr-d")]
    public void MakesSlugsOfOtherText(string text, string expected) => Assert.Equal(expected, Slug.From(text));

    [Theory]
    [InlineData("!!!")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("Привет")]
    public void NothingLeftThrows(string text)
    {
        var exception = Assert.Throws<ArgumentException>(() => Slug.From(text));

        Assert.Equal("text", exception.ParamName);
    }

    [Fact]
    public void NullThrows()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => Slug.From(null!));

        Assert.Equal("text", exception.ParamName);
    }
}
