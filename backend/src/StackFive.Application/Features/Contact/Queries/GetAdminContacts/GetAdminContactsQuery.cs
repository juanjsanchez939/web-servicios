using MediatR;
using StackFive.Application.Common.Models;
using StackFive.Application.Features.Contact.Dtos;

namespace StackFive.Application.Features.Contact.Queries.GetAdminContacts;

public sealed record GetAdminContactsQuery(
    string? Status = null,
    int Page = 1,
    int PageSize = 20) : IRequest<PagedResponse<AdminContactDto>>;
