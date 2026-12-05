using FluentValidation;
using MediatR;
using StackFive.Application.Common.Exceptions;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Features.Services.Dtos;
using StackFive.Domain.ValueObjects;

namespace StackFive.Application.Features.Services.GetServiceBySlug;

public sealed record GetServiceBySlugQuery(string Slug) : IRequest<ServiceDto>;

public sealed class GetServiceBySlugQueryValidator : AbstractValidator<GetServiceBySlugQuery>
{
    public GetServiceBySlugQueryValidator()
    {
        RuleFor(x => x.Slug)
            .Cascade(CascadeMode.Stop)
            .Must(v => !string.IsNullOrWhiteSpace(v))
            .WithMessage("El slug del servicio es obligatorio.")
            .Must(Slug.IsValid)
            .WithMessage("El formato del slug no es válido.");
    }
}

public sealed class GetServiceBySlugQueryHandler(IServiceCatalogRepository repository)
    : IRequestHandler<GetServiceBySlugQuery, ServiceDto>
{
    public async Task<ServiceDto> Handle(
        GetServiceBySlugQuery request,
        CancellationToken cancellationToken)
    {
        var slug = Slug.Create(request.Slug);
        var service = await repository.GetActiveBySlugAsync(slug, cancellationToken)
            ?? throw new NotFoundException("Servicio no encontrado.");

        return ServiceMapper.ToDto(service);
    }
}
