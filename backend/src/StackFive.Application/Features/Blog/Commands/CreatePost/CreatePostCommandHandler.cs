using MediatR;
using StackFive.Application.Common.Exceptions;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Features.Blog.Dtos;
using StackFive.Domain.Entities;
using StackFive.Domain.ValueObjects;

namespace StackFive.Application.Features.Blog.Commands.CreatePost;

public sealed class CreatePostCommandHandler(
    IBlogRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreatePostCommand, AdminPostDetailDto>
{
    public async Task<AdminPostDetailDto> Handle(
        CreatePostCommand request,
        CancellationToken cancellationToken)
    {
        var slug = Slug.Create(request.Slug);

        if (await repository.ExistsBySlugAsync(slug, excludeId: null, cancellationToken))
        {
            throw new ConflictException($"Ya existe un artículo con el slug '{slug.Value}'.");
        }

        var blocks = request.Body
            .Select(b => PostBlock.Create(b.Type, b.Text, b.Items))
            .ToArray();

        var post = BlogPost.Create(
            slug.Value,
            request.Title,
            request.Excerpt,
            request.Category,
            request.PublishedAt,
            request.ReadTimeMinutes,
            request.Author,
            request.Image,
            blocks,
            request.IsFeatured,
            request.IsPublished);

        await repository.AddAsync(post, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return AdminPostMapper.ToDetail(post);
    }
}
