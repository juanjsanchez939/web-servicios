using Microsoft.EntityFrameworkCore;
using StackFive.Application.Common.Interfaces;
using StackFive.Domain.Entities;
using StackFive.Domain.ValueObjects;

namespace StackFive.Infrastructure.Persistence.Repositories;

public sealed class ServiceCatalogRepository(AppDbContext dbContext) : IServiceCatalogRepository
{
    public async Task<IReadOnlyList<ServiceOffering>> GetActiveServicesAsync(
        CancellationToken cancellationToken = default) =>
        await dbContext.Services
            .AsNoTracking()
            .Where(s => s.IsActive)
            .OrderBy(s => s.DisplayOrder)
            .ThenBy(s => s.Slug)
            .ToListAsync(cancellationToken);

    public Task<ServiceOffering?> GetActiveBySlugAsync(
        Slug slug,
        CancellationToken cancellationToken = default) =>
        dbContext.Services
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.IsActive && s.Slug == slug, cancellationToken);

    public async Task<IReadOnlyList<ServiceFaq>> GetActiveFaqsAsync(
        CancellationToken cancellationToken = default) =>
        await dbContext.ServiceFaqs
            .AsNoTracking()
            .Where(f => f.IsActive)
            .OrderBy(f => f.DisplayOrder)
            .ThenBy(f => f.Code)
            .ToListAsync(cancellationToken);
}
