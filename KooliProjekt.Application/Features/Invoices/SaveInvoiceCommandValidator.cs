using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Invoices
{
    public class SaveInvoiceCommandValidator : AbstractValidator<SaveInvoiceCommand>
    {
        public SaveInvoiceCommandValidator(ApplicationDbContext dbContext)
        {
            // --- Id ---
            RuleFor(x => x.Id)
                .GreaterThanOrEqualTo(0).WithMessage("Id must be greater than or equal to 0.");

            RuleFor(x => x.Id)
                .Must(id => dbContext.Invoices.Any(invoice => invoice.Id == id))
                .When(x => x.Id > 0)
                .WithMessage("Invoice not found.");

            // --- Makstud arvet ei saa muuta ---
            RuleFor(x => x.Id)
                .Must(id => !dbContext.Invoices.Any(invoice => invoice.Id == id && invoice.PaidAt != null))
                .When(x => x.Id > 0)
                .WithMessage("Paid invoice cannot be modified.");

            // --- Kasutaja ---
            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("UserId must be greater than 0.");

            RuleFor(x => x.UserId)
                .Must(userId => dbContext.Users.Any(user => user.Id == userId))
                .When(x => x.UserId > 0)
                .WithMessage("User not found.");

            // --- Arve number ---
            RuleFor(x => x.InvoiceNumber)
                .NotEmpty().WithMessage("Invoice number is required.")
                .MaximumLength(50).WithMessage("Invoice number must not exceed 50 characters.");

            RuleFor(x => x.InvoiceNumber)
                .Must((command, invoiceNumber) => !dbContext.Invoices.Any(invoice =>
                    invoice.InvoiceNumber == invoiceNumber && invoice.Id != command.Id))
                .When(x => !string.IsNullOrEmpty(x.InvoiceNumber))
                .WithMessage("Invoice number is already in use.");

            // --- Kuupäevad ---
            RuleFor(x => x.InvoiceDate)
                .NotEmpty().WithMessage("Invoice date is required.");

            RuleFor(x => x.DueDate)
                .NotEmpty().WithMessage("Due date is required.")
                .GreaterThanOrEqualTo(x => x.InvoiceDate).WithMessage("Due date cannot be earlier than invoice date.");

            RuleFor(x => x.PaidAt)
                .Must((command, paidAt) => paidAt >= command.InvoiceDate)
                .When(x => x.PaidAt.HasValue)
                .WithMessage("Payment date cannot be earlier than invoice date.");

            // --- Käibemaks ---
            RuleFor(x => x.VatRate)
                .InclusiveBetween(0m, 30m).WithMessage("VAT rate must be between 0 and 30.");
        }
    }
}
