using System.Text.RegularExpressions;
using StackFive.Domain.Common;
using StackFive.Domain.Exceptions;

namespace StackFive.Domain.ValueObjects;

public sealed partial class Slug : ValueObject
{
    public const int MaxLength = 120;

    public string Value { get; }

    private Slug(string value)
    {
        Value = value;
    }

    public static Slug Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException("El slug es obligatorio.");
        }

        var normalized = value.Trim().ToLowerInvariant();

        if (normalized.Length > MaxLength || !SlugRegex().IsMatch(normalized))
        {
            throw new DomainException("El slug debe usar solo letras minúsculas, números y guiones.");
        }

        return new Slug(normalized);
    }

    public static bool IsValid(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        var normalized = value.Trim().ToLowerInvariant();
        return normalized.Length <= MaxLength && SlugRegex().IsMatch(normalized);
    }

    public override string ToString() => Value;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    [GeneratedRegex(@"^[a-z0-9]+(?:-[a-z0-9]+)*$", RegexOptions.CultureInvariant)]
    private static partial Regex SlugRegex();
}
