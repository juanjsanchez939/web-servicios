using MediatR;
using StackFive.Application.Common.Interfaces;
using StackFive.Application.Common.Models;
using StackFive.Application.Features.Contact.Dtos;
using StackFive.Domain.Enums;

namespace StackFive.Application.Features.Contact.Queries.GetAdminContacts;

public sealed class GetAdminContactsQueryHandler(IContactRepository repository)
    : IRequestHandler<GetAdminContactsQuery, PagedResponse<AdminContactDto>>
{
    public async Task<PagedResponse<AdminContactDto>> Handle(
        GetAdminContactsQuery request,
        CancellationToken cancellationToken)
    {
        ContactStatus? parsedStatus = null;
        if (!string.IsNullOrWhiteSpace(request.Status)
            && Enum.TryParse<ContactStatus>(request.Status.Trim(), ignoreCase: true, out var status))
        {
            parsedStatus = status;
        }

        var (items, total) = await repository.GetPagedAsync(
            parsedStatus,
            request.Page,
            request.PageSize,
            cancellationToken);

        return PagedResponse.Create(
            items.Select(AdminContactDto.FromEntity).ToArray(),
            request.Page,
            request.PageSize,
            total);
    }
}
