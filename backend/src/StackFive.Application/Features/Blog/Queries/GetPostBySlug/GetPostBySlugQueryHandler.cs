using MediatR;
using StackFive.Application.Common.Exceptions;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Features.Blog.Dtos;
using StackFive.Domain.ValueObjects;

namespace StackFive.Application.Features.Blog.Queries.GetPostBySlug;

public sealed class GetPostBySlugQueryHandler(IBlogRepository blogRepository)
    : IRequestHandler<GetPostBySlugQuery, PostDetailDto>
{
    public async Task<PostDetailDto> Handle(
        GetPostBySlugQuery request,
        CancellationToken cancellationToken)
    {
        var slug = Slug.Create(request.Slug);
        var post = await blogRepository.GetPublishedBySlugAsync(slug, cancellationToken)
            ?? throw new NotFoundException("Artículo no encontrado.");

        var related = request.RelatedLimit > 0
            ? await blogRepository.GetRelatedPublishedAsync(post, request.RelatedLimit, cancellationToken)
            : [];

        return PostMapper.ToDetailDto(post, related);
    }
}
