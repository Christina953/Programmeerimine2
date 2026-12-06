using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.InvoiceLines
{
    public class SaveInvoiceLineCommandValidator : AbstractValidator<SaveInvoiceLineCommand>
    {
        public SaveInvoiceLineCommandValidator(ApplicationDbContext dbContext)
        {
            // --- Id ---
            RuleFor(x => x.Id)
                .GreaterThanOrEqualTo(0).WithMessage("Id must be greater than or equal to 0.");

            RuleFor(x => x.Id)
                .Must(id => dbContext.InvoiceLines.Any(line => line.Id == id))
                .When(x => x.Id > 0)
                .WithMessage("Invoice line not found.");

            // --- Arve ---
            RuleFor(x => x.InvoiceId)
                .GreaterThan(0).WithMessage("InvoiceId must be greater than 0.");

            RuleFor(x => x.InvoiceId)
                .Must(invoiceId => dbContext.Invoices.Any(invoice => invoice.Id == invoiceId))
                .When(x => x.InvoiceId > 0)
                .WithMessage("Invoice not found.");

            // --- Makstud arve ridu ei saa muuta ---
            RuleFor(x => x.InvoiceId)
                .Must(invoiceId => !dbContext.Invoices.Any(invoice => invoice.Id == invoiceId && invoice.PaidAt != null))
                .When(x => x.InvoiceId > 0)
                .WithMessage("Cannot change lines of a paid invoice.");

            // --- Broneering (ei ole kohustuslik) ---
            RuleFor(x => x.BookingId)
                .Must(bookingId => dbContext.Bookings.Any(booking => booking.Id == bookingId))
                .When(x => x.BookingId.HasValue)
                .WithMessage("Booking not found.");

            // --- Rea sisu ---
            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required.")
                .MaximumLength(200).WithMessage("Description must not exceed 200 characters.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be greater than 0.");

            // --- Ühikuhind ei saa olla negatiivne ---
            RuleFor(x => x.UnitPrice)
                .GreaterThanOrEqualTo(0).WithMessage("Unit price cannot be negative.");
        }
    }
}
