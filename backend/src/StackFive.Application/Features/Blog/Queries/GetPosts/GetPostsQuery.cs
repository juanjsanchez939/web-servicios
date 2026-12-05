using MediatR;
using StackFive.Application.Features.Blog.Dtos;

namespace StackFive.Application.Features.Blog.Queries.GetPosts;

public sealed record GetPostsQuery(
    string? Category = null,
    bool? Featured = null,
    int Page = 1,
    int PageSize = 12) : IRequest<GetPostsResponse>;

public sealed record GetPostsResponse(
    IReadOnlyList<PostSummaryDto> Items,
    IReadOnlyList<string> Categories,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);
