using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Bookings
{
    public class SaveBookingCommandValidator : AbstractValidator<SaveBookingCommand>
    {
        public SaveBookingCommandValidator(ApplicationDbContext dbContext)
        {
            // --- Id ---
            RuleFor(x => x.Id)
                .GreaterThanOrEqualTo(0).WithMessage("Id must be greater than or equal to 0.");

            RuleFor(x => x.Id)
                .Must(id => dbContext.Bookings.Any(booking => booking.Id == id))
                .When(x => x.Id > 0)
                .WithMessage("Booking not found.");

            // --- Auto ---
            RuleFor(x => x.CarId)
                .GreaterThan(0).WithMessage("CarId must be greater than 0.");

            RuleFor(x => x.CarId)
                .Must(carId => dbContext.Cars.Any(car => car.Id == carId))
                .When(x => x.CarId > 0)
                .WithMessage("Car not found.");

            // Auto ei tohi olla juba broneeritud (teisel aktiivsel broneeringul pole EndTime'i)
            RuleFor(x => x.CarId)
                .Must((command, carId) => !dbContext.Bookings.Any(booking =>
                    booking.CarId == carId &&
                    booking.EndTime == null &&
                    booking.Id != command.Id))
                .When(x => x.CarId > 0)
                .WithMessage("Car is already booked.");

            // --- Kasutaja ---
            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("UserId must be greater than 0.");

            RuleFor(x => x.UserId)
                .Must(userId => dbContext.Users.Any(user => user.Id == userId))
                .When(x => x.UserId > 0)
                .WithMessage("User not found.");

            // --- Algus ---
            RuleFor(x => x.StartTime)
                .NotEmpty().WithMessage("Start time is required.");

            RuleFor(x => x.StartKilometers)
                .GreaterThanOrEqualTo(0).WithMessage("Start kilometers cannot be negative.");

            // --- Lõpp ---
            RuleFor(x => x.EndTime)
                .Must((command, endTime) => endTime > command.StartTime)
                .When(x => x.EndTime.HasValue)
                .WithMessage("End time must be later than start time.");

            RuleFor(x => x.EndKilometers)
                .Must((command, endKm) => endKm >= command.StartKilometers)
                .When(x => x.EndKilometers.HasValue)
                .WithMessage("End kilometers must be greater than or equal to start kilometers.");

            // lõpuaeg ja lõpunäit käivad koos
            RuleFor(x => x.EndKilometers)
                .NotNull()
                .When(x => x.EndTime.HasValue)
                .WithMessage("End kilometers are required when end time is given.");

            RuleFor(x => x.EndTime)
                .NotNull()
                .When(x => x.EndKilometers.HasValue)
                .WithMessage("End time is required when end kilometers are given.");
        }
    }
}
