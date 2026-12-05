using FluentValidation;
using MediatR;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Common.Models;

namespace StackFive.Application.Features.Admin.Posts;

public sealed record GetAdminPostsQuery(
    int Page = 1,
    int PageSize = 20) : IRequest<PagedResponse<AdminPostSummaryDto>>;

public sealed class GetAdminPostsQueryValidator : AbstractValidator<GetAdminPostsQuery>
{
    public GetAdminPostsQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).WithMessage("La página debe ser mayor o igual a 1.");
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100).WithMessage("El tamaño de página debe estar entre 1 y 100.");
    }
}

public sealed class GetAdminPostsQueryHandler(IBlogRepository repository)
    : IRequestHandler<GetAdminPostsQuery, PagedResponse<AdminPostSummaryDto>>
{
    public async Task<PagedResponse<AdminPostSummaryDto>> Handle(
        GetAdminPostsQuery request,
        CancellationToken cancellationToken)
    {
        var (items, total) = await repository.GetAllPagedAsync(
            request.Page,
            request.PageSize,
            cancellationToken);

        return PagedResponse.Create(
            items.Select(AdminPostMapper.ToSummary).ToArray(),
            request.Page,
            request.PageSize,
            total);
    }
}
