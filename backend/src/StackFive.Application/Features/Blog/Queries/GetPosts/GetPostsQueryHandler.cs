using MediatR;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Features.Blog.Dtos;

namespace StackFive.Application.Features.Blog.Queries.GetPosts;

public sealed class GetPostsQueryHandler(IBlogRepository blogRepository)
    : IRequestHandler<GetPostsQuery, GetPostsResponse>
{
    public async Task<GetPostsResponse> Handle(
        GetPostsQuery request,
        CancellationToken cancellationToken)
    {
        var normalizedCategory = string.IsNullOrWhiteSpace(request.Category)
            || string.Equals(request.Category.Trim(), "Todos", StringComparison.OrdinalIgnoreCase)
            ? null
            : request.Category.Trim();

        var (posts, totalCount) = await blogRepository.GetPublishedAsync(
            normalizedCategory,
            request.Featured,
            request.Page,
            request.PageSize,
            cancellationToken);

        var categories = await blogRepository.GetPublishedCategoriesAsync(cancellationToken);

        var totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)request.PageSize);

        return new GetPostsResponse(
            Items: posts.Select(PostMapper.ToSummaryDto).ToArray(),
            Categories: ["Todos", .. categories],
            Page: request.Page,
            PageSize: request.PageSize,
            TotalCount: totalCount,
            TotalPages: totalPages);
    }
}
