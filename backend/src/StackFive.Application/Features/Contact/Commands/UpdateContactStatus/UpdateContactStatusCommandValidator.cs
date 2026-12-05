using FluentValidation;
using StackFive.Domain.Enums;

namespace StackFive.Application.Features.Contact.Commands.UpdateContactStatus;

public sealed class UpdateContactStatusCommandValidator : AbstractValidator<UpdateContactStatusCommand>
{
    public UpdateContactStatusCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("El identificador de la consulta es obligatorio.");
        RuleFor(x => x.Status)
            .Cascade(CascadeMode.Stop)
            .Must(v => !string.IsNullOrWhiteSpace(v))
            .WithMessage("El estado es obligatorio.")
            .Must(v => Enum.TryParse<ContactStatus>(v, ignoreCase: true, out var parsed)
                && parsed != ContactStatus.New)
            .WithMessage("Estado no válido. Valores permitidos: Reviewed, Replied, Archived.");
    }
}
