using FluentValidation;
using KooliProjekt.Application.Data;
using System;
using System.Linq;

namespace KooliProjekt.Application.Features.Cars
{
    public class SaveCarCommandValidator : AbstractValidator<SaveCarCommand>
    {
        private static readonly string[] AllowedBodyTypes = { "Sedaan", "Universaal", "Mahtuniversaal", "Luukpära", "Maastur", "Minibuss", "Furgoon", "Pikap" };
        private static readonly string[] AllowedFuelTypes = { "Bensiin", "Diisel", "Elekter", "Hübriid" };
        private static readonly string[] AllowedTransmissions = { "Manuaal", "Automaat" };
        public SaveCarCommandValidator(ApplicationDbContext dbContext)
        {
            RuleFor(x => x.Id)
                .GreaterThanOrEqualTo(0).WithMessage("Id must be greater than or equal to 0.");

            RuleFor(x => x.Id)
                .Must(id => dbContext.Cars.Any(car => car.Id == id))
                .When(x => x.Id > 0)
                .WithMessage("Car not found.");

            RuleFor(x => x.RegNumber)
                .NotEmpty().WithMessage("Registration number is required.")
                .MaximumLength(10).WithMessage("Registration number must not exceed 10 characters.")
                .Custom((regNumber, context) =>
                {
                    var command = context.InstanceToValidate;
                    var regNumberExists = dbContext.Cars
                        .Any(car => car.RegNumber == command.RegNumber && car.Id != command.Id);
                    if (regNumberExists)
                    {
                        context.AddFailure("RegNumber", "A car with this registration number already exists.");
                    }
                });

            RuleFor(x => x.Brand)
                .NotEmpty().WithMessage("Brand is required.")
                .MaximumLength(50).WithMessage("Brand must not exceed 50 characters.");

            RuleFor(x => x.Model)
                .NotEmpty().WithMessage("Model is required.")
                .MaximumLength(50).WithMessage("Model must not exceed 50 characters.");

            RuleFor(x => x.BodyType)
                .NotEmpty().WithMessage("Body type is required.")
                .Must(bodytype => AllowedBodyTypes.Contains(bodytype))
                .WithMessage("Bodytype must be one of: Sedaan, Universaal, Mahtuniversaal, Luukpära, Maastur, Minibuss, Furgoon, Pikap.");

            RuleFor(x => x.FuelType)
                .NotEmpty().WithMessage("Fuel type is required.")
                .Must(fueltype => AllowedFuelTypes.Contains(fueltype))
                .WithMessage("Fueltype must be one of: Bensiin, Diisel, Elekter, Hübriid.");

            RuleFor(x => x.Transmission)
                .NotEmpty().WithMessage("Transmission type is required.")
                .Must(transmissiontype => AllowedTransmissions.Contains(transmissiontype))
                .WithMessage("Transmissiontype must be one of: Manuaal, Automaat.");

            RuleFor(x => x.Year)
                .GreaterThanOrEqualTo(1990).WithMessage("Year must be 1990 or later.")
                .LessThanOrEqualTo(DateTime.Now.Year).WithMessage($"Year cannot be later than {DateTime.Now.Year}.");

            RuleFor(x => x.Seats)
                .InclusiveBetween(2, 9)
                .WithMessage("Seats must be between 2 and 9.");

            RuleFor(x => x.PricePerMinute)
                .GreaterThanOrEqualTo(0).WithMessage("Price per minute cannot be a negative value.");

            RuleFor(x => x.PricePerKilometer)
                .GreaterThanOrEqualTo(0).WithMessage("Price per kilometer cannot be a negative value.");

            RuleFor(x => x.CarTypeId)
                .Must(carTypeId => dbContext.CarTypes.Any(carType => carType.Id == carTypeId))
                .WithMessage("Car type not found.");


        }
    }
}
