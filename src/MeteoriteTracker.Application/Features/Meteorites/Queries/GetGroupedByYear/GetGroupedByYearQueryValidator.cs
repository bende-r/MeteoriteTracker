using FluentValidation;

namespace MeteoriteTracker.Application.Features.Meteorites.Queries.GetGroupedByYear
{
    public class GetGroupedByYearQueryValidator : AbstractValidator<GetGroupedByYearQuery>
    {
        public GetGroupedByYearQueryValidator()
        {
            RuleFor(q => q.YearFrom)
                .LessThanOrEqualTo(q => q.YearTo).When(q => q.YearFrom.HasValue && q.YearTo.HasValue)
                .WithMessage("'Год С' не может быть больше 'Года По'.");

            RuleFor(q => q.YearTo)
                .LessThanOrEqualTo(DateTime.UtcNow.Year)
                .WithMessage("Год не может быть в будущем.");

            RuleFor(q => q.RecClass)
                .MaximumLength(100).WithMessage("Длина класса метеорита не должна превышать 100 символов.");
        }
    }
}