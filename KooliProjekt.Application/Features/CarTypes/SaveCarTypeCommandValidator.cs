using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.CarTypes
{
    public class SaveCarTypeCommandValidator : AbstractValidator<SaveCarTypeCommand>
    {
        public SaveCarTypeCommandValidator(ApplicationDbContext dbContext)
        {
            RuleFor(x => x.Id)
                .GreaterThanOrEqualTo(0).WithMessage("Id must be greater than or equal to 0.");

            RuleFor(x => x.Id)
                .Must(id => dbContext.CarTypes.Any(carType => carType.Id == id))
                .When(x => x.Id > 0)
                .WithMessage("Car type not found.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(50).WithMessage("Name must not exceed 50 characters.");

            RuleFor(x => x.Name)
                .Must((command, name) => !dbContext.CarTypes.Any(carType => carType.Name == name && carType.Id != command.Id))
                .When(x => !string.IsNullOrEmpty(x.Name))
                .WithMessage("A car type with this name already exists.");
        }
    }
}
