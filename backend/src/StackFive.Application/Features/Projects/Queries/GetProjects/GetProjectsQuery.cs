using MediatR;
using StackFive.Application.Features.Projects.Dtos;

namespace StackFive.Application.Features.Projects.Queries.GetProjects;

public sealed record GetProjectsQuery : IRequest<IReadOnlyList<ProjectDto>>;
