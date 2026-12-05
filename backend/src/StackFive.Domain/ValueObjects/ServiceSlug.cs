using StackFive.Domain.Common;
using StackFive.Domain.Exceptions;

namespace StackFive.Domain.ValueObjects;

public sealed class ServiceSlug : ValueObject
{
    public const int MaxLength = 40;

    private static readonly HashSet<string> AllowedSlugs = new(StringComparer.Ordinal)
    {
        "frontend",
        "backend",
        "devops",
        "ia-fullstack",
        "analisis",
    };

    public static IReadOnlyCollection<string> Allowed => AllowedSlugs;

    public string Value { get; }

    private ServiceSlug(string value)
    {
        Value = value;
    }

    public static ServiceSlug Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException("Elige un servicio.");
        }

        var normalized = value.Trim().ToLowerInvariant();

        if (!AllowedSlugs.Contains(normalized))
        {
            throw new DomainException("Elige un servicio válido.");
        }

        return new ServiceSlug(normalized);
    }

    public static bool IsValid(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        return AllowedSlugs.Contains(value.Trim().ToLowerInvariant());
    }

    public override string ToString() => Value;

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
