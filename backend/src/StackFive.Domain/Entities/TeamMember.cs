using StackFive.Domain.Common;
using StackFive.Domain.Exceptions;
using StackFive.Domain.ValueObjects;

namespace StackFive.Domain.Entities;

public sealed class TeamMember : Entity
{
    public const int MaxNameLength = 120;
    public const int MaxRoleLength = 120;
    public const int MaxShortRoleLength = 60;
    public const int MaxImageUrlLength = 300;
    public const int MaxBioLength = 500;

    public Slug Slug { get; private set; } = null!;
    public string Name { get; private set; } = string.Empty;
    public string Role { get; private set; } = string.Empty;
    public string ShortRole { get; private set; } = string.Empty;
    public string ImageUrl { get; private set; } = string.Empty;
    public string Bio { get; private set; } = string.Empty;
    public IReadOnlyList<string> Skills { get; private set; } = [];
    public IReadOnlyList<string> Tools { get; private set; } = [];
    public IReadOnlyList<string> Contributions { get; private set; } = [];
    public int DisplayOrder { get; private set; }
    public bool IsActive { get; private set; } = true;

    private TeamMember()
    {
    }

    public static TeamMember Create(
        string slug,
        string name,
        string role,
        string shortRole,
        string imageUrl,
        string bio,
        IEnumerable<string> skills,
        IEnumerable<string> tools,
        IEnumerable<string> contributions,
        int displayOrder = 0,
        bool isActive = true)
    {
        var slugVo = Slug.Create(slug);

        return new TeamMember
        {
            Slug = slugVo,
            Name = ValidateRequired(name, MaxNameLength, "El nombre es obligatorio."),
            Role = ValidateRequired(role, MaxRoleLength, "El rol es obligatorio."),
            ShortRole = ValidateRequired(shortRole, MaxShortRoleLength, "El rol corto es obligatorio."),
            ImageUrl = ValidateRequired(imageUrl, MaxImageUrlLength, "La imagen es obligatoria."),
            Bio = ValidateRequired(bio, MaxBioLength, "La biografía es obligatoria."),
            Skills = NormalizeList(skills, "Debe indicar al menos una habilidad."),
            Tools = NormalizeList(tools, "Debe indicar al menos una herramienta."),
            Contributions = NormalizeList(contributions, "Debe indicar al menos un aporte."),
            DisplayOrder = displayOrder,
            IsActive = isActive,
        };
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
