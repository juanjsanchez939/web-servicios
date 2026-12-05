using FluentValidation;
using MediatR;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Common.Models;
using StackFive.Domain.Entities;
using StackFive.Domain.Enums;

namespace StackFive.Application.Features.Admin.Contacts;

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

public sealed record GetAdminContactsQuery(
    string? Status = null,
    int Page = 1,
    int PageSize = 20) : IRequest<PagedResponse<AdminContactDto>>;

public sealed class GetAdminContactsQueryValidator : AbstractValidator<GetAdminContactsQuery>
{
    public GetAdminContactsQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).WithMessage("La página debe ser mayor o igual a 1.");
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100).WithMessage("El tamaño de página debe estar entre 1 y 100.");
        RuleFor(x => x.Status)
            .Must(s => Enum.TryParse<ContactStatus>(s, ignoreCase: true, out _))
            .WithMessage("El estado indicado no es válido (New, Reviewed, Replied, Archived).")
            .When(x => !string.IsNullOrWhiteSpace(x.Status));
    }
}

public sealed class GetAdminContactsQueryHandler(IContactRepository repository)
    : IRequestHandler<GetAdminContactsQuery, PagedResponse<AdminContactDto>>
{
    public async Task<PagedResponse<AdminContactDto>> Handle(
        GetAdminContactsQuery request,
        CancellationToken cancellationToken)
    {
        ContactStatus? parsedStatus = null;
        if (!string.IsNullOrWhiteSpace(request.Status)
            && Enum.TryParse<ContactStatus>(request.Status.Trim(), ignoreCase: true, out var status))
        {
            parsedStatus = status;
        }

        var (items, total) = await repository.GetPagedAsync(
            parsedStatus,
            request.Page,
            request.PageSize,
            cancellationToken);

        return PagedResponse.Create(
            items.Select(AdminContactDto.FromEntity).ToArray(),
            request.Page,
            request.PageSize,
            total);
    }
}
