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

            RuleFor(q => q.PageNumber)
                .GreaterThanOrEqualTo(1).WithMessage("Номер страницы должен быть больше или равен 1.");

            RuleFor(q => q.PageSize)
                .InclusiveBetween(5, 100).WithMessage("Размер страницы должен быть в диапазоне от 5 до 100.");
        }
    }
}