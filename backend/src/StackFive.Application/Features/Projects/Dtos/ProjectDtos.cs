using StackFive.Domain.Entities;

namespace StackFive.Application.Features.Projects.Dtos;

public sealed record ProjectDto(
    Guid Id,
    string Slug,
    string Title,
    string? Summary,
    string? Client,
    string? Result,
    string? Image,
    IReadOnlyList<string> Stack);

public static class ProjectMapper
{
    public static ProjectDto ToDto(Project project) =>
        new(
            Id: project.Id,
            Slug: project.Slug.Value,
            Title: project.Title,
            Summary: project.Summary,
            Client: project.Client,
            Result: project.Result,
            Image: project.ImageUrl,
            Stack: project.Stack);
}
