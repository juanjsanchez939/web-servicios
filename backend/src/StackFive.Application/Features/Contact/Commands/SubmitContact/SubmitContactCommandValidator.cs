using FluentValidation;
using StackFive.Domain.Entities;
using StackFive.Domain.ValueObjects;

namespace StackFive.Application.Features.Contact.Commands.SubmitContact;

public sealed class SubmitContactCommandValidator : AbstractValidator<SubmitContactCommand>
{
    public SubmitContactCommandValidator()
    {
        RuleFor(x => x.Name)
            .Must(v => !string.IsNullOrWhiteSpace(v))
            .WithMessage("Escribe tu nombre.")
            .MaximumLength(ContactMessage.MaxNameLength)
            .WithMessage($"El nombre no puede superar los {ContactMessage.MaxNameLength} caracteres.");

        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .Must(v => !string.IsNullOrWhiteSpace(v))
            .WithMessage("Escribe tu email.")
            .Must(Email.IsValid)
            .WithMessage("Introduce un email válido.");

        RuleFor(x => x.Company)
            .MaximumLength(ContactMessage.MaxCompanyLength)
            .WithMessage($"La empresa no puede superar los {ContactMessage.MaxCompanyLength} caracteres.")
            .When(x => !string.IsNullOrWhiteSpace(x.Company));

        RuleFor(x => x.Service)
            .Cascade(CascadeMode.Stop)
            .Must(v => !string.IsNullOrWhiteSpace(v))
            .WithMessage("Elige un servicio.")
            .Must(ServiceSlug.IsValid)
            .WithMessage("Elige un servicio válido.");

        RuleFor(x => x.Message)
            .Cascade(CascadeMode.Stop)
            .Must(v => !string.IsNullOrWhiteSpace(v))
            .WithMessage("Cuéntanos qué necesitas.")
            .Must(v => v!.Trim().Length >= ContactMessage.MinMessageLength)
            .WithMessage($"Añade un poco más de contexto (mínimo {ContactMessage.MinMessageLength} caracteres).")
            .Must(v => v!.Trim().Length <= ContactMessage.MaxMessageLength)
            .WithMessage($"El mensaje no puede superar los {ContactMessage.MaxMessageLength} caracteres.");

        RuleFor(x => x.Consent)
            .Equal(true)
            .WithMessage("Necesitamos tu consentimiento para responderte.");
    }
}
