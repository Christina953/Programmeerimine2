using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.InvoiceLines
{
    public class DeleteInvoiceLineCommandHandler : IRequestHandler<DeleteInvoiceLineCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public DeleteInvoiceLineCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(DeleteInvoiceLineCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var invoiceLine = await _dbContext.InvoiceLines
                .FindAsync(new object[] { request.Id }, cancellationToken);
            if (invoiceLine == null)
            {
                return result.AddError("Cannot find invoice line with ID " + request.Id);
            }

            var invoice = await _dbContext.Invoices
                .FindAsync(new object[] { invoiceLine.InvoiceId }, cancellationToken);
            if (invoice == null)
            {
                return result.AddError("Cannot find invoice with ID " + invoiceLine.InvoiceId);
            }
            if (invoice.PaidAt != null)
            {
                return result.AddError("Cannot delete lines of a paid invoice.");
            }

            await _dbContext.InvoiceLines
                .Where(line => line.Id == request.Id)
                .ExecuteDeleteAsync(cancellationToken);

            var total = await _dbContext.InvoiceLines
                .Where(line => line.InvoiceId == invoice.Id)
                .SumAsync(line => line.LineTotal, cancellationToken);
            invoice.TotalAmount = total;
            invoice.VatAmount = Math.Round(total * invoice.VatRate / 100, 2);
            invoice.GrandTotal = invoice.TotalAmount + invoice.VatAmount;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}
