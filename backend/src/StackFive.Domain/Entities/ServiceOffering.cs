using StackFive.Domain.Common;
using StackFive.Domain.Exceptions;
using StackFive.Domain.ValueObjects;

namespace StackFive.Domain.Entities;

public sealed class ServiceOffering : Entity
{
    public const int MaxTitleLength = 120;
    public const int MaxShortTitleLength = 60;
    public const int MaxExcerptLength = 300;
    public const int MaxIconLength = 40;
    public const int MaxImageUrlLength = 300;
    public const int MaxIdealForLength = 200;
    public const int MaxDurationLength = 60;
    public const int MaxSummaryLength = 600;

    public Slug Slug { get; private set; } = null!;
    public string Title { get; private set; } = string.Empty;
    public string ShortTitle { get; private set; } = string.Empty;
    public string Excerpt { get; private set; } = string.Empty;
    public string Icon { get; private set; } = string.Empty;
    public string ImageUrl { get; private set; } = string.Empty;
    public string IdealFor { get; private set; } = string.Empty;
    public string Duration { get; private set; } = string.Empty;
    public string Summary { get; private set; } = string.Empty;
    public IReadOnlyList<string> Features { get; private set; } = [];
    public IReadOnlyList<string> Deliverables { get; private set; } = [];
    public IReadOnlyList<string> Stack { get; private set; } = [];
    public int DisplayOrder { get; private set; }
    public bool IsActive { get; private set; } = true;

    private ServiceOffering()
    {
    }

    public static ServiceOffering Create(
        string slug,
        string title,
        string shortTitle,
        string excerpt,
        string icon,
        string imageUrl,
        string idealFor,
        string duration,
        string summary,
        IEnumerable<string> features,
        IEnumerable<string> deliverables,
        IEnumerable<string> stack,
        int displayOrder = 0,
        bool isActive = true)
    {
        var slugVo = Slug.Create(slug);
        var cleanFeatures = NormalizeList(features, "El servicio debe incluir al menos una característica.");
        var cleanDeliverables = NormalizeList(deliverables, "El servicio debe incluir al menos un entregable.");
        var cleanStack = NormalizeList(stack, "El servicio debe incluir al menos una tecnología.");

        return new ServiceOffering
        {
            Slug = slugVo,
            Title = ValidateRequired(title, MaxTitleLength, "El título del servicio es obligatorio."),
            ShortTitle = ValidateRequired(shortTitle, MaxShortTitleLength, "El título corto es obligatorio."),
            Excerpt = ValidateRequired(excerpt, MaxExcerptLength, "El extracto es obligatorio."),
            Icon = ValidateRequired(icon, MaxIconLength, "El icono es obligatorio."),
            ImageUrl = ValidateRequired(imageUrl, MaxImageUrlLength, "La imagen es obligatoria."),
            IdealFor = ValidateRequired(idealFor, MaxIdealForLength, "El campo 'ideal para' es obligatorio."),
            Duration = ValidateRequired(duration, MaxDurationLength, "La duración estimada es obligatoria."),
            Summary = ValidateRequired(summary, MaxSummaryLength, "El resumen del servicio es obligatorio."),
            Features = cleanFeatures,
            Deliverables = cleanDeliverables,
            Stack = cleanStack,
            DisplayOrder = displayOrder,
            IsActive = isActive,
        };
    }

    public void Deactivate()
    {
        if (!IsActive)
        {
            return;
        }

        IsActive = false;
        Touch();
    }

    private static string ValidateRequired(string value, int maxLength, string message)
    {
        var trimmed = value?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(trimmed))
        {
            throw new DomainException(message);
        }

        if (trimmed.Length > maxLength)
        {
            throw new DomainException($"El texto no puede superar los {maxLength} caracteres.");
        }

        return trimmed;
    }

    private static string[] NormalizeList(IEnumerable<string> items, string emptyMessage)
    {
        var cleaned = items?
            .Select(i => i?.Trim() ?? string.Empty)
            .Where(i => !string.IsNullOrWhiteSpace(i))
            .ToArray()
            ?? [];

        if (cleaned.Length == 0)
        {
            throw new DomainException(emptyMessage);
        }

        return cleaned;
    }
}
