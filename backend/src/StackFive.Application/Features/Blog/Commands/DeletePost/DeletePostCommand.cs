using MediatR;

namespace StackFive.Application.Features.Blog.Commands.DeletePost;

public sealed record DeletePostCommand(Guid Id) : IRequest;
