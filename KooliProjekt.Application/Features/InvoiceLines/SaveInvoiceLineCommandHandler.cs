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
    public class SaveInvoiceLineCommandHandler : IRequestHandler<SaveInvoiceLineCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;
        public SaveInvoiceLineCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<OperationResult> Handle(SaveInvoiceLineCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var invoice = await _dbContext.Invoices
                .FindAsync(new object[] { request.InvoiceId }, cancellationToken);
            if (invoice == null)
            {
                return result.AddPropertyError("InvoiceId", "Cannot find invoice with ID " + request.InvoiceId);
            }
            if (invoice.PaidAt != null)
            {
                return result.AddError("Cannot change lines of a paid invoice.");
            }
            if (request.BookingId != null)
            {
                var bookingExists = await _dbContext.Bookings
                    .AnyAsync(booking => booking.Id == request.BookingId, cancellationToken);
                if (!bookingExists)
                {
                    return result.AddPropertyError("BookingId", "Cannot find booking with ID " + request.BookingId);
                }
            }

            var invoiceLine = new InvoiceLine();
            if (request.Id == 0)
            {
                _dbContext.Add(invoiceLine);
            }
            else
            {
                invoiceLine = await _dbContext.FindAsync<InvoiceLine>(request.Id);
            }

            invoiceLine.InvoiceId = request.InvoiceId;
            invoiceLine.BookingId = request.BookingId;
            invoiceLine.Description = request.Description;
            invoiceLine.Quantity = request.Quantity;
            invoiceLine.UnitPrice = request.UnitPrice;
            invoiceLine.LineTotal = Math.Round(request.Quantity * request.UnitPrice, 2);

            await _dbContext.SaveChangesAsync(cancellationToken);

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
