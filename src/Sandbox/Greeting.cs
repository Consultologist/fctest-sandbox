namespace Sandbox;

/// <summary>A tiny piece of code for factoryctl's test build to work on.</summary>
public static class Greeting
{
    /// <summary>Returns a greeting for <paramref name="name"/>.</summary>
    public static string For(string name) => $"Hello, {name}!";

    /// <summary>Returns a farewell for <paramref name="name"/>.</summary>
    public static string Farewell(string name) => $"Goodbye, {name}!";
}
