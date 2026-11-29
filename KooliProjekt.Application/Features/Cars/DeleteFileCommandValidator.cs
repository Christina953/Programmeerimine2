using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Cars
{
    public class DeleteFileCommandValidator : AbstractValidator<DeleteFileCommand>
    {
        public DeleteFileCommandValidator(ApplicationDbContext dbContext)
        {
            RuleFor(x => x.CarId)
                .GreaterThan(0).WithMessage("CarId must be greater than 0.");

            RuleFor(x => x.CarId)
                .Must(carId => dbContext.Cars.Any(car => car.Id == carId))
                .When(x => x.CarId > 0)
                .WithMessage("Car not found.");

            RuleFor(x => x.FileName)
                .NotEmpty().WithMessage("File name is required.");
        }
    }
}
