using MediatR;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Features.Services.Dtos;

namespace StackFive.Application.Features.Services.GetServices;

public sealed record GetServicesQuery : IRequest<IReadOnlyList<ServiceDto>>;

public sealed class GetServicesQueryHandler(IServiceCatalogRepository repository)
    : IRequestHandler<GetServicesQuery, IReadOnlyList<ServiceDto>>
{
    public async Task<IReadOnlyList<ServiceDto>> Handle(
        GetServicesQuery request,
        CancellationToken cancellationToken)
    {
        var services = await repository.GetActiveServicesAsync(cancellationToken);
        return services.Select(ServiceMapper.ToDto).ToArray();
    }
}
