using MediatR;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Features.Services.Dtos;

namespace StackFive.Application.Features.Services.GetServiceFaqs;

public sealed record GetServiceFaqsQuery : IRequest<IReadOnlyList<ServiceFaqDto>>;

public sealed class GetServiceFaqsQueryHandler(IServiceCatalogRepository repository)
    : IRequestHandler<GetServiceFaqsQuery, IReadOnlyList<ServiceFaqDto>>
{
    public async Task<IReadOnlyList<ServiceFaqDto>> Handle(
        GetServiceFaqsQuery request,
        CancellationToken cancellationToken)
    {
        var faqs = await repository.GetActiveFaqsAsync(cancellationToken);
        return faqs.Select(ServiceMapper.ToFaqDto).ToArray();
    }
}
