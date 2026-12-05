using MediatR;
using StackFive.Application.Common.Exceptions;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Features.Contact.Dtos;
using StackFive.Domain.Enums;

namespace StackFive.Application.Features.Contact.Commands.UpdateContactStatus;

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
