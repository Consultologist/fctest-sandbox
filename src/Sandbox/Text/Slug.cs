using System.Globalization;
using System.Text;

namespace Sandbox.Text;

/// <summary>Makes URL slugs out of text.</summary>
public static class Slug
{
    /// <summary>
    /// Returns <paramref name="text"/> as a URL slug: lower case, accents removed, every run of
    /// characters other than <c>a</c>-<c>z</c> and <c>0</c>-<c>9</c> turned into one <c>-</c>, and
    /// no <c>-</c> at either end. For example <c>Crème brûlée</c> gives <c>creme-brulee</c>.
    /// </summary>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Nothing of <paramref name="text"/> is left in the slug.</exception>
    public static string From(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        var slug = new StringBuilder(text.Length);
        var separatorPending = false;

        // Form D splits an accented letter into the letter and its accents (non-spacing marks).
        foreach (var character in text.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            var lower = char.ToLowerInvariant(character);

            if (lower is (>= 'a' and <= 'z') or (>= '0' and <= '9'))
            {
                if (separatorPending && slug.Length > 0)
                {
                    slug.Append('-');
                }

                slug.Append(lower);
                separatorPending = false;
            }
            else
            {
                separatorPending = true;
            }
        }

        if (slug.Length == 0)
        {
            throw new ArgumentException($"Nothing of '{text}' is left in a slug.", nameof(text));
        }

        return slug.ToString();
    }
}
