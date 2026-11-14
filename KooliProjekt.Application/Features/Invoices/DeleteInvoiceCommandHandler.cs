using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Invoices
{
    public class DeleteInvoiceCommandHandler : IRequestHandler<DeleteInvoiceCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public DeleteInvoiceCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(DeleteInvoiceCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var invoiceIsPaid = await _dbContext.Invoices
                .AnyAsync(invoice => invoice.Id == request.Id && invoice.PaidAt != null, cancellationToken);

            if (invoiceIsPaid)
            {
                result.AddError("Cannot delete invoice that has been paid.");
                return result;
            }

            await _dbContext.InvoiceLines
                .Where(invoiceLine => invoiceLine.InvoiceId == request.Id)
                .ExecuteDeleteAsync(cancellationToken);

            await _dbContext.Invoices
                .Where(invoice => invoice.Id == request.Id)
                .ExecuteDeleteAsync(cancellationToken);

            return result;
        }
    }
}
