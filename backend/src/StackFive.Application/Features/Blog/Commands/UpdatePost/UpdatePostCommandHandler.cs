using MediatR;
using StackFive.Application.Common.Exceptions;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Features.Blog.Dtos;
using StackFive.Domain.ValueObjects;

namespace StackFive.Application.Features.Blog.Commands.UpdatePost;

public sealed class UpdatePostCommandHandler(
    IBlogRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdatePostCommand, AdminPostDetailDto>
{
    public async Task<AdminPostDetailDto> Handle(
        UpdatePostCommand request,
        CancellationToken cancellationToken)
    {
        var post = await repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Artículo no encontrado.");

        var slug = Slug.Create(request.Slug);
        if (await repository.ExistsBySlugAsync(slug, excludeId: post.Id, cancellationToken))
        {
            throw new ConflictException($"Ya existe otro artículo con el slug '{slug.Value}'.");
        }

        var blocks = request.Body
            .Select(b => PostBlock.Create(b.Type, b.Text, b.Items))
            .ToArray();

        post.Update(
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

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return AdminPostMapper.ToDetail(post);
    }
}
