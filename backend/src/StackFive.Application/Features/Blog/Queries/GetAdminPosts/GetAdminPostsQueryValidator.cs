using FluentValidation;

namespace StackFive.Application.Features.Blog.Queries.GetAdminPosts;

public sealed class GetAdminPostsQueryValidator : AbstractValidator<GetAdminPostsQuery>
{
    public GetAdminPostsQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).WithMessage("La página debe ser mayor o igual a 1.");
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100).WithMessage("El tamaño de página debe estar entre 1 y 100.");
    }
}
