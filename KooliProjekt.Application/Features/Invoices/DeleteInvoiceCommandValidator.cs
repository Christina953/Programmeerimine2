using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Invoices
{
    public class DeleteInvoiceCommandValidator : AbstractValidator<DeleteInvoiceCommand>
    {
        public DeleteInvoiceCommandValidator(ApplicationDbContext dbContext)
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Id must be greater than 0.");

            RuleFor(x => x.Id)
                .Must(id => dbContext.Invoices.Any(invoice => invoice.Id == id))
                .When(x => x.Id > 0)
                .WithMessage("Invoice not found.");

            RuleFor(x => x.Id)
                .Must(id => !dbContext.Invoices.Any(invoice => invoice.Id == id && invoice.PaidAt != null))
                .When(x => x.Id > 0)
                .WithMessage("Cannot delete invoice that has been paid.");
        }
    }
}