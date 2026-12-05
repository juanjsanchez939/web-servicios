using StackFive.Domain.Entities;
using StackFive.Domain.ValueObjects;

namespace StackFive.Application.Common.Interfaces;

public interface IServiceCatalogRepository
{
    Task<IReadOnlyList<ServiceOffering>> GetActiveServicesAsync(CancellationToken cancellationToken = default);
    Task<ServiceOffering?> GetActiveBySlugAsync(Slug slug, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ServiceFaq>> GetActiveFaqsAsync(CancellationToken cancellationToken = default);
}
