using MediatR;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Common.Models;
using StackFive.Application.Features.Blog.Dtos;

namespace StackFive.Application.Features.Blog.Queries.GetAdminPosts;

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
