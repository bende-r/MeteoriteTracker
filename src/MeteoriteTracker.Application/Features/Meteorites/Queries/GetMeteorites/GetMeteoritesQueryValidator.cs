using FluentValidation;

namespace MeteoriteTracker.Application.Features.Meteorites.Queries.GetMeteorites
{
    public class GetMeteoritesQueryValidator : AbstractValidator<GetMeteoritesQuery>
    {
        public GetMeteoritesQueryValidator()
        {
            RuleFor(q => q.YearFrom)
                .LessThanOrEqualTo(q => q.YearTo).When(q => q.YearFrom.HasValue && q.YearTo.HasValue)
                .WithMessage("'Год С' не может быть больше 'Года По'.");

            RuleFor(q => q.NameContains)
                .MaximumLength(100).WithMessage("Длина поисковой строки по имени не должна превышать 100 символов.");
        }
    }
}