using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.CarTypes
{
    public class DeleteCarTypeCommandValidator : AbstractValidator<DeleteCarTypeCommand>
    {
        public DeleteCarTypeCommandValidator(ApplicationDbContext dbContext)
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Id must be greater than 0.");

            RuleFor(x => x.Id)
                .Must(id => dbContext.CarTypes.Any(carType => carType.Id == id))
                .When(x => x.Id > 0)
                .WithMessage("Car type not found.");

            RuleFor(x => x.Id)
                .Must(id => !dbContext.Cars.Any(car => car.CarTypeId == id))
                .WithMessage("Cannot delete car type with ID {PropertyValue} because of existing cars.");
        }
    }
}
