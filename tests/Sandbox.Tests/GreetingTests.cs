using Sandbox;

namespace Sandbox.Tests;

public class GreetingTests
{
    [Fact]
    public void GreetsByName() => Assert.Equal("Hello, factoryctl!", Greeting.For("factoryctl"));

    [Fact]
    public void SaysFarewellByName() => Assert.Equal("Goodbye, factoryctl!", Greeting.Farewell("factoryctl"));
}
