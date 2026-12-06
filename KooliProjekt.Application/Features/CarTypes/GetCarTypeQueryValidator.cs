using FluentValidation;

namespace KooliProjekt.Application.Features.CarTypes
{
    public class GetCarTypeQueryValidator : AbstractValidator<GetCarTypeQuery>
    {
        public GetCarTypeQueryValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Id must be greater than 0.");
        }
    }
}
