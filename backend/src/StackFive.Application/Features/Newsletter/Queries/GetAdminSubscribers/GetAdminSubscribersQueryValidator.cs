using FluentValidation;

namespace StackFive.Application.Features.Newsletter.Queries.GetAdminSubscribers;

public sealed class GetAdminSubscribersQueryValidator : AbstractValidator<GetAdminSubscribersQuery>
{
    public GetAdminSubscribersQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).WithMessage("La página debe ser mayor o igual a 1.");
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100).WithMessage("El tamaño de página debe estar entre 1 y 100.");
    }
}
