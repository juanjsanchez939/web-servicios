using MediatR;
using StackFive.Application.Features.Blog.Dtos;

namespace StackFive.Application.Features.Blog.Commands.UpdatePost;

public sealed record UpdatePostCommand(
    Guid Id,
    string Slug,
    string Title,
    string Excerpt,
    string Category,
    DateOnly PublishedAt,
    int ReadTimeMinutes,
    string Author,
    string Image,
    bool IsFeatured,
    bool IsPublished,
    IReadOnlyList<PostBlockDto> Body) : IRequest<AdminPostDetailDto>;
