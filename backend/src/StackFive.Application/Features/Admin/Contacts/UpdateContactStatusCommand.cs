using FluentValidation;
using MediatR;
using StackFive.Application.Common.Exceptions;
using StackFive.Application.Common.Interfaces;
using StackFive.Domain.Enums;

namespace StackFive.Application.Features.Admin.Contacts;

public sealed record UpdateContactStatusCommand(Guid Id, string Status) : IRequest<AdminContactDto>;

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

public sealed class UpdateContactStatusCommandHandler(
    IContactRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateContactStatusCommand, AdminContactDto>
{
    public async Task<AdminContactDto> Handle(
        UpdateContactStatusCommand request,
        CancellationToken cancellationToken)
    {
        var contact = await repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Consulta de contacto no encontrada.");

        var nextStatus = Enum.Parse<ContactStatus>(request.Status.Trim(), ignoreCase: true);

        switch (nextStatus)
        {
            case ContactStatus.Reviewed:
                contact.MarkAsReviewed();
                break;
            case ContactStatus.Replied:
                contact.MarkAsReplied();
                break;
            case ContactStatus.Archived:
                contact.Archive();
                break;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return AdminContactDto.FromEntity(contact);
    }
}
