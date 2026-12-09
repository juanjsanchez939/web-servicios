using MediatR;
using StackFive.Application.Features.Blog.Dtos;

namespace StackFive.Application.Features.Blog.Commands.CreatePost;

public sealed record CreatePostCommand(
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
