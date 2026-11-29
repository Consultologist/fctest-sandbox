using Sandbox;

namespace Sandbox.Tests;

public class GreetingTests
{
    [Fact]
    public void GreetsByName() => Assert.Equal("Hello, factoryctl!", Greeting.For("factoryctl"));
}
