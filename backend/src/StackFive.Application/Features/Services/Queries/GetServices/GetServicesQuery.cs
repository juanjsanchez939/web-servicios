using MediatR;
using StackFive.Application.Features.Services.Dtos;

namespace StackFive.Application.Features.Services.Queries.GetServices;

public sealed record GetServicesQuery : IRequest<IReadOnlyList<ServiceDto>>;
