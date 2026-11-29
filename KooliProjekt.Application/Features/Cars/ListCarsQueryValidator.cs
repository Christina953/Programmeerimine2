using FluentValidation;

namespace KooliProjekt.Application.Features.Cars
{
    public class ListCarsQueryValidator : AbstractValidator<ListCarsQuery>
    {
        public ListCarsQueryValidator()
        {
            // Lehekülgi loetakse alates 1-st
            RuleFor(x => x.Page)
                .GreaterThanOrEqualTo(1).WithMessage("Page must be at least 1.");

            // Ühel lehel 1 kuni 100 autot
            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100).WithMessage("Page size must be between 1 and 100.");
        }
    }
}