using StackFive.Domain.Entities;

namespace StackFive.Application.Features.Contact.Dtos;

public sealed record AdminContactDto(
    Guid Id,
    string Name,
    string Email,
    string? Company,
    string Service,
    string Message,
    string Status,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc)
{
    public static AdminContactDto FromEntity(ContactMessage entity) =>
        new(
            entity.Id,
            entity.Name,
            entity.Email.Value,
            entity.Company,
            entity.Service.Value,
            entity.Message,
            entity.Status.ToString(),
            entity.CreatedAtUtc,
            entity.UpdatedAtUtc);
}
