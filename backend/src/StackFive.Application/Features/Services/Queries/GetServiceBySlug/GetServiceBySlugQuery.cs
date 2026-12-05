using MediatR;
using StackFive.Application.Features.Services.Dtos;

namespace StackFive.Application.Features.Services.Queries.GetServiceBySlug;

public sealed record GetServiceBySlugQuery(string Slug) : IRequest<ServiceDto>;
