using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Bookings
{
    public class DeleteBookingCommandValidator : AbstractValidator<DeleteBookingCommand>
    {
        public DeleteBookingCommandValidator(ApplicationDbContext dbContext)
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Id must be greater than 0.");

            RuleFor(x => x.Id)
                .Must(id => dbContext.Bookings.Any(booking => booking.Id == id))
                .When(x => x.Id > 0)
                .WithMessage("Booking not found.");

            RuleFor(x => x.Id)
                .Must(id => !dbContext.InvoiceLines.Any(invoiceLine => invoiceLine.BookingId == id))
                .WithMessage("Cannot delete booking with ID {PropertyValue} because of existing invoice.");
        }
    }
}