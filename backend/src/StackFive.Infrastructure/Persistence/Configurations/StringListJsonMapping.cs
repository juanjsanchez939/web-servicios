using System.Text.Json;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace StackFive.Infrastructure.Persistence.Configurations;

internal static class StringListJsonMapping
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static ValueConverter<IReadOnlyList<string>, string> Converter { get; } =
        new(
            list => JsonSerializer.Serialize(list, JsonOptions),
            json => JsonSerializer.Deserialize<string[]>(json, JsonOptions) ?? Array.Empty<string>());

    public static ValueComparer<IReadOnlyList<string>> Comparer { get; } =
        new(
            (a, b) => a != null && b != null && a.SequenceEqual(b, StringComparer.Ordinal),
            list => list.Aggregate(0, (hash, item) => HashCode.Combine(hash, StringComparer.Ordinal.GetHashCode(item))),
            list => list.ToArray());
}
