using MediatR;
using StackFive.Application.Features.Contact.Dtos;

namespace StackFive.Application.Features.Contact.Commands.UpdateContactStatus;

public sealed record UpdateContactStatusCommand(Guid Id, string Status) : IRequest<AdminContactDto>;
