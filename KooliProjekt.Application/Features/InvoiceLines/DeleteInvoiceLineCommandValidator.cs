using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.InvoiceLines
{
    public class DeleteInvoiceLineCommandValidator : AbstractValidator<DeleteInvoiceLineCommand>
    {
        public DeleteInvoiceLineCommandValidator(ApplicationDbContext dbContext)
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Id must be greater than 0.");

            RuleFor(x => x.Id)
                .Must(id => dbContext.InvoiceLines.Any(line => line.Id == id))
                .When(x => x.Id > 0)
                .WithMessage("Invoice line not found.");

            RuleFor(x => x.Id)
                .Must(id => !dbContext.Invoices.Any(invoice =>
                    invoice.PaidAt != null &&
                    invoice.InvoiceLines.Any(line => line.Id == id)))
                .When(x => x.Id > 0)
                .WithMessage("Cannot delete lines of a paid invoice.");
        }
    }
}
