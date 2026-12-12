using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;

namespace KooliProjekt.Application.Features.Public
{
    public class StartRentalCommandValidator : AbstractValidator<StartRentalCommand>
    {
        public StartRentalCommandValidator(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            // --- Auto ---
            RuleFor(x => x.CarId)
                .GreaterThan(0).WithMessage("CarId must be greater than 0.");

            RuleFor(x => x.CarId)
                .Must(carId => dbContext.Cars.Any(car => car.Id == carId))
                .When(x => x.CarId > 0)
                .WithMessage("Car not found.");

            RuleFor(x => x.CarId)
                .Must(carId => !dbContext.Bookings.Any(booking => booking.CarId == carId && booking.EndTime == null))
                .When(x => x.CarId > 0)
                .WithMessage("This car is not available.");

            // --- ainult üks rent korraga ---
            RuleFor(x => x)
                .Must(command =>
                {
                    var userId = userProvider.GetUserId();
                    return !dbContext.Bookings.Any(booking => booking.UserId == userId && booking.EndTime == null);
                })
                .WithMessage("You already have an active rental.");

            // --- Algnäit ---
            RuleFor(x => x.StartKilometers)
                .GreaterThanOrEqualTo(0).WithMessage("Start kilometers cannot be negative.");

            RuleFor(x => x.StartKilometers)
                .Custom((startKm, context) =>
                {
                    var command = context.InstanceToValidate;
                    var lastEndKm = dbContext.Bookings
                        .Where(booking => booking.CarId == command.CarId && booking.EndKilometers != null)
                        .Max(booking => booking.EndKilometers);

                    if (lastEndKm != null && startKm < lastEndKm)
                    {
                        context.AddFailure("StartKilometers",
                            "Start kilometers cannot be less than the car's last reading (" + lastEndKm + " km).");
                    }
                });
        }
    }
}