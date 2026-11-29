using FluentValidation;
using KooliProjekt.Application.Data;
using System.Linq;

namespace KooliProjekt.Application.Features.Cars
{
    public class DeleteCarCommandValidator : AbstractValidator<DeleteCarCommand>
    {
        public DeleteCarCommandValidator(ApplicationDbContext dbContext)
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Id must be greater than 0.");
            
            RuleFor(x => x.Id)
                .Must(id => dbContext.Cars.Any(car => car.Id == id))
                .When(x => x.Id > 0)
                .WithMessage("Car not found.");

            RuleFor(x => x.Id)
                .Must(id => !dbContext.Bookings.Any(booking => booking.CarId == id))
                .WithMessage("Cannot delete car with ID {PropertyValue} because of booking history.");
        }

    }
}
