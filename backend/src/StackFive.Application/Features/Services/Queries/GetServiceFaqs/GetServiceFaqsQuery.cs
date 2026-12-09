using MediatR;
using StackFive.Application.Features.Services.Dtos;

namespace StackFive.Application.Features.Services.Queries.GetServiceFaqs;

public sealed record GetServiceFaqsQuery : IRequest<IReadOnlyList<ServiceFaqDto>>;
