using MediatR;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Common.Models;
using StackFive.Application.Features.Newsletter.Dtos;

namespace StackFive.Application.Features.Newsletter.Queries.GetAdminSubscribers;

public sealed class GetAdminSubscribersQueryHandler(INewsletterRepository repository)
    : IRequestHandler<GetAdminSubscribersQuery, PagedResponse<AdminSubscriberDto>>
{
    public async Task<PagedResponse<AdminSubscriberDto>> Handle(
        GetAdminSubscribersQuery request,
        CancellationToken cancellationToken)
    {
        var (items, total) = await repository.GetPagedAsync(
            request.ActiveOnly,
            request.Page,
            request.PageSize,
            cancellationToken);

        return PagedResponse.Create(
            items.Select(AdminSubscriberDto.FromEntity).ToArray(),
            request.Page,
            request.PageSize,
            total);
    }
}
