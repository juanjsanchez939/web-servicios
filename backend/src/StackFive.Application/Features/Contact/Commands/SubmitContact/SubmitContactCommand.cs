using MediatR;

namespace StackFive.Application.Features.Contact.Commands.SubmitContact;

public sealed record SubmitContactCommand(
    string Name,
    string Email,
    string? Company,
    string Service,
    string Message,
    bool Consent) : IRequest<SubmitContactResponse>;

public sealed record SubmitContactResponse(
    Guid Id,
    bool Ok,
    DateTime CreatedAtUtc);
