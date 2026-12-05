using StackFive.Domain.Common;
using StackFive.Domain.Exceptions;

namespace StackFive.Domain.ValueObjects;

public sealed class PostBlock : ValueObject
{
    private static readonly HashSet<string> AllowedTypes = new(StringComparer.Ordinal)
    {
        "p",
        "h2",
        "h3",
        "code",
        "ul",
        "quote",
    };

    public string Type { get; }
    public string? Text { get; }
    public IReadOnlyList<string>? Items { get; }

    private PostBlock(string type, string? text, IReadOnlyList<string>? items)
    {
        Type = type;
        Text = text;
        Items = items;
    }

    public static PostBlock Create(string type, string? text = null, IEnumerable<string>? items = null)
    {
        var normalizedType = (type ?? string.Empty).Trim().ToLowerInvariant();
        if (!AllowedTypes.Contains(normalizedType))
        {
            throw new DomainException($"Tipo de bloque de artículo no soportado: '{type}'.");
        }

        if (normalizedType == "ul")
        {
            var cleanedItems = items?
                .Select(i => i?.Trim() ?? string.Empty)
                .Where(i => !string.IsNullOrWhiteSpace(i))
                .ToArray()
                ?? [];

            if (cleanedItems.Length == 0)
            {
                throw new DomainException("Un bloque de lista ('ul') requiere al menos un elemento.");
            }

            return new PostBlock(normalizedType, text: null, items: cleanedItems);
        }

        var trimmedText = text?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(trimmedText))
        {
            throw new DomainException($"El bloque '{normalizedType}' requiere texto.");
        }

        return new PostBlock(normalizedType, trimmedText, items: null);
    }

    public static PostBlock Paragraph(string text) => Create("p", text);
    public static PostBlock H2(string text) => Create("h2", text);
    public static PostBlock H3(string text) => Create("h3", text);
    public static PostBlock Code(string text) => Create("code", text);
    public static PostBlock Quote(string text) => Create("quote", text);
    public static PostBlock List(params string[] items) => Create("ul", items: items);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Type;
        yield return Text;
        if (Items is not null)
        {
            foreach (var item in Items)
            {
                yield return item;
            }
        }
    }
}
