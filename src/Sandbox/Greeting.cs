using System.Globalization;
using Humanizer;

namespace Sandbox;

/// <summary>A tiny piece of code for factoryctl's test build to work on.</summary>
public static class Greeting
{
    private const string Hello = "Hello";

    private static readonly CultureInfo English = CultureInfo.GetCultureInfo("en");

    /// <summary>Returns a greeting for <paramref name="name"/>.</summary>
    public static string For(string name) => Phrase(Hello, name);

    /// <summary>Returns a farewell for <paramref name="name"/>.</summary>
    public static string Farewell(string name) => Phrase("Goodbye", name);

    /// <summary>Returns a welcome for <paramref name="name"/>.</summary>
    public static string Welcome(string name) => Phrase("Welcome", name);

    /// <summary>
    /// Returns the morning greeting for <paramref name="name"/>, with the spaces around the name
    /// trimmed, for example <c>Good afternoon, Ada!</c>.
    /// </summary>
    public static string Morning(string name) => Phrase("Good afternoon", name.Trim());

    /// <summary>
    /// Returns the good-night greeting for <paramref name="name"/>, for example
    /// <c>Good night, Ada!</c>.
    /// </summary>
    public static string Night(string name) => Phrase("Good night", name);

    /// <summary>
    /// Returns the evening greeting for <paramref name="name"/>, for example
    /// <c>Good evening, Ada!</c>.
    /// </summary>
    public static string Evening(string name) => Phrase("Good evening", name);

    /// <summary>
    /// Returns the cheers greeting for <paramref name="name"/>, for example
    /// <c>Cheers, Ada!</c>.
    /// </summary>
    public static string Cheers(string name) => Phrase("Cheers", name);

    /// <summary>
    /// Returns the short greeting for <paramref name="name"/>, for example
    /// <c>Hi, Ada!</c>.
    /// </summary>
    public static string Hi(string name) => Phrase("Hi", name);

    /// <summary>
    /// Returns the casual greeting for <paramref name="name"/>, for example
    /// <c>Hey, Ada!</c>.
    /// </summary>
    public static string Hey(string name) => Phrase("Hey", name);

    /// <summary>
    /// Returns a formal greeting for <paramref name="name"/> with <paramref name="title"/>, for
    /// example <c>Good day, Dr Lovelace!</c>. An empty title is left out:
    /// <c>Good day, Lovelace!</c>.
    /// </summary>
    public static string Formal(string title, string name) =>
        Phrase("Good day", string.IsNullOrEmpty(title) ? name : $"{title} {name}");

    /// <summary>Returns the greeting for <paramref name="name"/> in upper case.</summary>
    public static string Shout(string name) => Phrase(Hello, name).ToUpperInvariant();

    /// <summary>Returns the greeting for <paramref name="name"/> in lower case.</summary>
    public static string Whisper(string name) => Phrase(Hello, name).ToLowerInvariant();

    /// <summary>Returns the greeting for <paramref name="name"/> twice, separated by one space.</summary>
    public static string Twice(string name)
    {
        var greeting = Phrase(Hello, name);

        return $"{greeting} {greeting}";
    }

    /// <summary>
    /// Returns the greeting for <paramref name="name"/> in double quotes, for example
    /// <c>"Hello, Ada!"</c>.
    /// </summary>
    public static string Quoted(string name) => $"\"{Phrase(Hello, name)}\"";

    /// <summary>
    /// Returns one greeting for all of <paramref name="names"/>, for example
    /// <c>Hello, Ada, Grace and Alan!</c>.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="names"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="names"/> is empty.</exception>
    public static string ForAll(IEnumerable<string> names)
    {
        ArgumentNullException.ThrowIfNull(names);

        var all = names.ToList();

        return all.Count switch
        {
            0 => throw new ArgumentException("There are no names to greet.", nameof(names)),
            1 => Phrase(Hello, all[0]),
            _ => Phrase(Hello, $"{string.Join(", ", all.Take(all.Count - 1))} and {all[^1]}"),
        };
    }

    /// <summary>
    /// Returns the greeting for <paramref name="name"/> with its characters in reverse order,
    /// for example <c>!adA ,olleH</c>.
    /// </summary>
    public static string Backwards(string name)
    {
        var characters = Phrase(Hello, name).ToCharArray();
        Array.Reverse(characters);

        return new string(characters);
    }

    /// <summary>
    /// Returns the greeting for <paramref name="name"/> as a URL slug, for example
    /// <c>hello-ada</c>.
    /// </summary>
    public static string Slug(string name) => Text.Slug.From(Phrase(Hello, name));

    /// <summary>
    /// Returns a greeting for <paramref name="name"/> followed by <paramref name="times"/> written
    /// in English words, for example <c>Hello, Ada! (three times)</c>.
    /// </summary>
    public static string Count(string name, int times) =>
        $"{Phrase(Hello, name)} ({times.ToWords(English)} {"time".ToQuantity(times, ShowQuantityAs.None)})";

    /// <summary>
    /// Returns a greeting for <paramref name="name"/> in the language named by
    /// <paramref name="language"/>: an ISO 639-1 code (<c>en</c>, <c>fr</c>, <c>es</c> or
    /// <c>de</c>), in any case.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="language"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="language"/> is not a known language.</exception>
    public static string InLanguage(string name, string language)
    {
        ArgumentNullException.ThrowIfNull(language);

        return language.ToLowerInvariant() switch
        {
            "en" => Phrase(Hello, name),
            "fr" => Phrase("Bonjour", name),
            "es" => Phrase("Hola", name),
            "de" => Phrase("Hallo", name),
            _ => throw new ArgumentException($"Unknown language '{language}'.", nameof(language)),
        };
    }

    /// <summary>Builds the text every greeting shares: <c>&lt;word&gt;, &lt;name&gt;!</c>.</summary>
    private static string Phrase(string word, string name) => $"{word}, {name}!";
}
