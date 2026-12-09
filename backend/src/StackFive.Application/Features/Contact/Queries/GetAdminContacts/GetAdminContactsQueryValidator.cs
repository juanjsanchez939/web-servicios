using FluentValidation;
using StackFive.Domain.Enums;

namespace StackFive.Application.Features.Contact.Queries.GetAdminContacts;

public sealed class GetAdminContactsQueryValidator : AbstractValidator<GetAdminContactsQuery>
{
    public GetAdminContactsQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).WithMessage("La página debe ser mayor o igual a 1.");
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100).WithMessage("El tamaño de página debe estar entre 1 y 100.");
        RuleFor(x => x.Status)
            .Must(s => Enum.TryParse<ContactStatus>(s, ignoreCase: true, out _))
            .WithMessage("El estado indicado no es válido (New, Reviewed, Replied, Archived).")
            .When(x => !string.IsNullOrWhiteSpace(x.Status));
    }
}
