using MediatR;
using StackFive.Application.Common.Models;
using StackFive.Application.Features.Newsletter.Dtos;

namespace StackFive.Application.Features.Newsletter.Queries.GetAdminSubscribers;

public sealed record GetAdminSubscribersQuery(
    bool? ActiveOnly = null,
    int Page = 1,
    int PageSize = 20) : IRequest<PagedResponse<AdminSubscriberDto>>;
