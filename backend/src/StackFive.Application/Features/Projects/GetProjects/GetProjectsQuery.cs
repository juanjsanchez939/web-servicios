using MediatR;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Features.Projects.Dtos;

namespace StackFive.Application.Features.Projects.GetProjects;

public sealed record GetProjectsQuery : IRequest<IReadOnlyList<ProjectDto>>;

public sealed class GetProjectsQueryHandler(IProjectRepository repository)
    : IRequestHandler<GetProjectsQuery, IReadOnlyList<ProjectDto>>
{
    public async Task<IReadOnlyList<ProjectDto>> Handle(
        GetProjectsQuery request,
        CancellationToken cancellationToken)
    {
        var projects = await repository.GetPublishedProjectsAsync(cancellationToken);
        return projects.Select(ProjectMapper.ToDto).ToArray();
    }
}
