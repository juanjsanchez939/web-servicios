using MediatR;
using StackFive.Application.Features.Blog.Dtos;

namespace StackFive.Application.Features.Blog.Queries.GetPostBySlug;

public sealed record GetPostBySlugQuery(
    string Slug,
    int RelatedLimit = 3) : IRequest<PostDetailDto>;
