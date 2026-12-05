using MediatR;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Features.Services.Dtos;

namespace StackFive.Application.Features.Services.Queries.GetServices;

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
