using FluentValidation;

namespace KooliProjekt.Application.Features.Public
{
    public class CarPhotoQueryValidator : AbstractValidator<CarPhotoQuery>
    {
        public CarPhotoQueryValidator()
        {
            RuleFor(x => x.CarId)
                .GreaterThan(0).WithMessage("CarId must be greater than 0.");

            RuleFor(x => x.FileName)
                .NotEmpty().WithMessage("File name is required.");
        }
    }
}