using StackFive.Domain.Common;
using StackFive.Domain.Enums;
using StackFive.Domain.Exceptions;
using StackFive.Domain.ValueObjects;

namespace StackFive.Domain.Entities;

public sealed class ContactMessage : Entity
{
    public const int MaxNameLength = 120;
    public const int MaxCompanyLength = 120;
    public const int MinMessageLength = 20;
    public const int MaxMessageLength = 4000;

    public string Name { get; private set; } = string.Empty;
    public Email Email { get; private set; } = null!;
    public string? Company { get; private set; }
    public ServiceSlug Service { get; private set; } = null!;
    public string Message { get; private set; } = string.Empty;
    public bool Consent { get; private set; }
    public ContactStatus Status { get; private set; } = ContactStatus.New;

    private ContactMessage()
    {
    }

    public static ContactMessage Create(
        string name,
        string email,
        string? company,
        string service,
        string message,
        bool consent)
    {
        var trimmedName = name?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(trimmedName))
        {
            throw new DomainException("Escribe tu nombre.");
        }

        if (trimmedName.Length > MaxNameLength)
        {
            throw new DomainException($"El nombre no puede superar los {MaxNameLength} caracteres.");
        }

        var emailVo = Email.Create(email);
        var serviceVo = ServiceSlug.Create(service);

        var trimmedCompany = string.IsNullOrWhiteSpace(company) ? null : company.Trim();
        if (trimmedCompany is not null && trimmedCompany.Length > MaxCompanyLength)
        {
            throw new DomainException($"La empresa no puede superar los {MaxCompanyLength} caracteres.");
        }

        var trimmedMessage = message?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(trimmedMessage))
        {
            throw new DomainException("Cuéntanos qué necesitas.");
        }

        if (trimmedMessage.Length < MinMessageLength)
        {
            throw new DomainException($"Añade un poco más de contexto (mínimo {MinMessageLength} caracteres).");
        }

        if (trimmedMessage.Length > MaxMessageLength)
        {
            throw new DomainException($"El mensaje no puede superar los {MaxMessageLength} caracteres.");
        }

        if (!consent)
        {
            throw new DomainException("Necesitamos tu consentimiento para responderte.");
        }

        return new ContactMessage
        {
            Name = trimmedName,
            Email = emailVo,
            Company = trimmedCompany,
            Service = serviceVo,
            Message = trimmedMessage,
            Consent = true,
            Status = ContactStatus.New,
        };
    }

    public void MarkAsReviewed()
    {
        Status = ContactStatus.Reviewed;
        Touch();
    }

    public void MarkAsReplied()
    {
        Status = ContactStatus.Replied;
        Touch();
    }

    public void Archive()
    {
        Status = ContactStatus.Archived;
        Touch();
    }
}
