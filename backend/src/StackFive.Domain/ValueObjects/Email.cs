using System.Text.RegularExpressions;
using StackFive.Domain.Common;
using StackFive.Domain.Exceptions;

namespace StackFive.Domain.ValueObjects;

public sealed partial class Email : ValueObject
{
    public const int MaxLength = 254;

    public string Value { get; }

    private Email(string value)
    {
        Value = value;
    }

    public static Email Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException("Escribe tu email.");
        }

        var normalized = value.Trim().ToLowerInvariant();

        if (normalized.Length > MaxLength || !EmailRegex().IsMatch(normalized))
        {
            throw new DomainException("Introduce un email válido.");
        }

        return new Email(normalized);
    }

    public static bool IsValid(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        var normalized = value.Trim().ToLowerInvariant();
        return normalized.Length <= MaxLength && EmailRegex().IsMatch(normalized);
    }

    public override string ToString() => Value;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    [GeneratedRegex(@"^[^\s@]+@[^\s@]+\.[^\s@]{2,}$", RegexOptions.CultureInvariant)]
    private static partial Regex EmailRegex();
}
