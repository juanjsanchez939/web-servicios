using StackFive.Domain.Entities;

namespace StackFive.Application.Common.Interfaces;

public interface IProjectRepository
{
    Task<IReadOnlyList<Project>> GetPublishedProjectsAsync(CancellationToken cancellationToken = default);
}
