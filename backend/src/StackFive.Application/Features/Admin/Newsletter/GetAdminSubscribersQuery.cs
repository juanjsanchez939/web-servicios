using FluentValidation;
using MediatR;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Common.Models;
using StackFive.Domain.Entities;

namespace StackFive.Application.Features.Admin.Newsletter;

public sealed record AdminSubscriberDto(
    Guid Id,
    string Email,
    bool IsActive,
    DateTime SubscribedAtUtc,
    DateTime? UnsubscribedAtUtc)
{
    public static AdminSubscriberDto FromEntity(NewsletterSubscriber entity) =>
        new(
            entity.Id,
            entity.Email.Value,
            entity.IsActive,
            entity.SubscribedAtUtc,
            entity.UnsubscribedAtUtc);
}

public sealed record GetAdminSubscribersQuery(
    bool? ActiveOnly = null,
    int Page = 1,
    int PageSize = 20) : IRequest<PagedResponse<AdminSubscriberDto>>;

public sealed class GetAdminSubscribersQueryValidator : AbstractValidator<GetAdminSubscribersQuery>
{
    public GetAdminSubscribersQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).WithMessage("La página debe ser mayor o igual a 1.");
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100).WithMessage("El tamaño de página debe estar entre 1 y 100.");
    }
}

public sealed class GetAdminSubscribersQueryHandler(INewsletterRepository repository)
    : IRequestHandler<GetAdminSubscribersQuery, PagedResponse<AdminSubscriberDto>>
{
    public async Task<PagedResponse<AdminSubscriberDto>> Handle(
        GetAdminSubscribersQuery request,
        CancellationToken cancellationToken)
    {
        var (items, total) = await repository.GetPagedAsync(
            request.ActiveOnly,
            request.Page,
            request.PageSize,
            cancellationToken);

        return PagedResponse.Create(
            items.Select(AdminSubscriberDto.FromEntity).ToArray(),
            request.Page,
            request.PageSize,
            total);
    }
}
