using MediatR;
using StackFive.Application.Common.Models;
using StackFive.Application.Features.Blog.Dtos;

namespace StackFive.Application.Features.Blog.Queries.GetAdminPosts;

public sealed record GetAdminPostsQuery(
    int Page = 1,
    int PageSize = 20) : IRequest<PagedResponse<AdminPostSummaryDto>>;
