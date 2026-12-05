using StackFive.Domain.Entities;

namespace StackFive.Application.Features.Services.Dtos;

public sealed record ServiceDto(
    Guid Id,
    string Slug,
    string Title,
    string ShortTitle,
    string Excerpt,
    string Icon,
    string Image,
    string IdealFor,
    string Duration,
    string Summary,
    IReadOnlyList<string> Features,
    IReadOnlyList<string> Deliverables,
    IReadOnlyList<string> Stack);

public sealed record ServiceFaqDto(
    string Id,
    string Question,
    string Answer);

public static class ServiceMapper
{
    public static ServiceDto ToDto(ServiceOffering service) =>
        new(
            Id: service.Id,
            Slug: service.Slug.Value,
            Title: service.Title,
            ShortTitle: service.ShortTitle,
            Excerpt: service.Excerpt,
            Icon: service.Icon,
            Image: service.ImageUrl,
            IdealFor: service.IdealFor,
            Duration: service.Duration,
            Summary: service.Summary,
            Features: service.Features,
            Deliverables: service.Deliverables,
            Stack: service.Stack);

    public static ServiceFaqDto ToFaqDto(ServiceFaq faq) =>
        new(
            Id: faq.Code.Value,
            Question: faq.Question,
            Answer: faq.Answer);
}
