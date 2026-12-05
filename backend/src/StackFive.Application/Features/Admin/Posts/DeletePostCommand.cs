using MediatR;
using StackFive.Application.Common.Exceptions;
using StackFive.Application.Common.Interfaces;

namespace StackFive.Application.Features.Admin.Posts;

public sealed record DeletePostCommand(Guid Id) : IRequest;

public sealed class DeletePostCommandHandler(
    IBlogRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeletePostCommand>
{
    public async Task Handle(DeletePostCommand request, CancellationToken cancellationToken)
    {
        var post = await repository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Artículo no encontrado.");

        repository.Remove(post);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
