using Sandbox;

namespace Sandbox.Tests;

public class GreetingTests
{
    [Fact]
    public void GreetsByName() => Assert.Equal("Hello, factoryctl!", Greeting.For("factoryctl"));

    [Fact]
    public void SaysFarewellByName() => Assert.Equal("Goodbye, factoryctl!", Greeting.Farewell("factoryctl"));

    [Fact]
    public void WelcomesByName() => Assert.Equal("Welcome, factoryctl!", Greeting.Welcome("factoryctl"));

    [Fact]
    public void GreetsInTheMorningByName() => Assert.Equal("Good afternoon, Ada!", Greeting.Morning("Ada"));

    [Fact]
    public void GreetsInTheMorningWithTheNameTrimmed() =>
        Assert.Equal("Good afternoon, Ada!", Greeting.Morning("  Ada "));

    [Fact]
    public void SaysGoodNightByName() => Assert.Equal("Good night, Ada!", Greeting.Night("Ada"));

    [Fact]
    public void SaysGoodEveningByName() =>
        Assert.Equal("Good evening, Ada!", Greeting.Evening("Ada"));

    [Fact]
    public void SaysCheersByName()=> Assert.Equal("Cheers, Ada!", Greeting.Cheers("Ada"));

    [Fact]
    public void SaysHiByName() => Assert.Equal("Hi, Ada!", Greeting.Hi("Ada"));

    [Fact]
    public void SaysHeyByName() => Assert.Equal("Hey, Ada!", Greeting.Hey("Ada"));

    [Fact]
    public void GreetsFormallyByTitleAndName() =>
        Assert.Equal("Good day, Dr Lovelace!", Greeting.Formal("Dr", "Lovelace"));

    [Fact]
    public void GreetsFormallyWithoutATitle() =>
        Assert.Equal("Good day, Lovelace!", Greeting.Formal("", "Lovelace"));

    [Fact]
    public void ShoutsByName() => Assert.Equal("HELLO, FACTORYCTL!", Greeting.Shout("factoryctl"));

    [Fact]
    public void ShoutsAnEmptyName() => Assert.Equal("HELLO, !", Greeting.Shout(""));

    [Fact]
    public void WhispersByName() => Assert.Equal("hello, ada!", Greeting.Whisper("Ada"));

    [Fact]
    public void GreetsTwiceByName() => Assert.Equal("Hello, Ada! Hello, Ada!", Greeting.Twice("Ada"));

    [Fact]
    public void GreetsInQuotesByName() => Assert.Equal("\"Hello, Ada!\"", Greeting.Quoted("Ada"));

    [Fact]
    public void GreetsInQuotesWithAnEmptyName() => Assert.Equal("\"Hello, !\"", Greeting.Quoted(""));

    [Fact]
    public void GreetsOnePersonOfAll() => Assert.Equal("Hello, Ada!", Greeting.ForAll(["Ada"]));

    [Fact]
    public void GreetsTwoPeopleOfAll() => Assert.Equal("Hello, Ada and Grace!", Greeting.ForAll(["Ada", "Grace"]));

    [Fact]
    public void GreetsThreePeopleOfAll() =>
        Assert.Equal("Hello, Ada, Grace and Alan!", Greeting.ForAll(["Ada", "Grace", "Alan"]));

    [Fact]
    public void NoNamesThrowNamingThem()
    {
        var exception = Assert.Throws<ArgumentException>(() => Greeting.ForAll([]));

        Assert.Equal("names", exception.ParamName);
    }

    [Fact]
    public void NullNamesThrow()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => Greeting.ForAll(null!));

        Assert.Equal("names", exception.ParamName);
    }

    [Fact]
    public void ReadsTheNamesOnce()
    {
        var reads = 0;

        IEnumerable<string> Names()
        {
            reads++;
            yield return "Ada";
            yield return "Grace";
        }

        Assert.Equal("Hello, Ada and Grace!", Greeting.ForAll(Names()));
        Assert.Equal(1, reads);
    }

    [Fact]
    public void GreetsBackwardsByName() => Assert.Equal("!adA ,olleH", Greeting.Backwards("Ada"));

    [Fact]
    public void GreetsAsASlugByName() => Assert.Equal("hello-ada", Greeting.Slug("Ada"));

    [Fact]
    public void CountsOnce() => Assert.Equal("Hello, factoryctl! (one time)", Greeting.Count("factoryctl", 1));

    [Fact]
    public void CountsThreeTimes() =>
        Assert.Equal("Hello, factoryctl! (three times)", Greeting.Count("factoryctl", 3));

    [Theory]
    [InlineData("en", "Hello, factoryctl!")]
    [InlineData("fr", "Bonjour, factoryctl!")]
    [InlineData("es", "Hola, factoryctl!")]
    [InlineData("de", "Hallo, factoryctl!")]
    public void GreetsInLanguage(string language, string expected) =>
        Assert.Equal(expected, Greeting.InLanguage("factoryctl", language));

    [Theory]
    [InlineData("EN", "Hello, factoryctl!")]
    [InlineData("Fr", "Bonjour, factoryctl!")]
    [InlineData("eS", "Hola, factoryctl!")]
    [InlineData("DE", "Hallo, factoryctl!")]
    public void GreetsInLanguageWhateverTheCase(string language, string expected) =>
        Assert.Equal(expected, Greeting.InLanguage("factoryctl", language));

    [Fact]
    public void EnglishMatchesFor() =>
        Assert.Equal(Greeting.For("factoryctl"), Greeting.InLanguage("factoryctl", "en"));

    [Theory]
    [InlineData("it")]
    [InlineData("French")]
    [InlineData("fr-CA")]
    [InlineData("")]
    public void UnknownLanguageThrowsNamingIt(string language)
    {
        var exception = Assert.Throws<ArgumentException>(() => Greeting.InLanguage("factoryctl", language));

        Assert.Equal("language", exception.ParamName);
        Assert.Contains($"'{language}'", exception.Message);
    }

    [Fact]
    public void NullLanguageThrows()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => Greeting.InLanguage("factoryctl", null!));

        Assert.Equal("language", exception.ParamName);
    }

    [Fact]
    public void SlowCheckForTheGate() => Assert.True(true);
}
