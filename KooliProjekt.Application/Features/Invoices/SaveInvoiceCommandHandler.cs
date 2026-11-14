using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;


namespace KooliProjekt.Application.Features.Invoices
{
    public class SaveInvoiceCommandHandler : IRequestHandler<SaveInvoiceCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;
        public SaveInvoiceCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<OperationResult> Handle(SaveInvoiceCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var userExists = await _dbContext.Users
                .AnyAsync(user => user.Id == request.UserId);
            if (!userExists)
            {
                return result.AddPropertyError("UserId", "Cannot find user with ID " + request.UserId);
            }
            var invoiceNumberTaken = await _dbContext.Invoices
                .AnyAsync(invoice => invoice.InvoiceNumber == request.InvoiceNumber && invoice.Id != request.Id, cancellationToken);
            if (invoiceNumberTaken)
            {
                return result.AddPropertyError("InvoiceNumber", "Invoice number " + request.InvoiceNumber + " is already in use.");
            }
            var invoice = new Invoice();
            if (request.Id == 0)
            {
                _dbContext.Add(invoice);
            }
            else
            {
                invoice = await _dbContext.FindAsync<Invoice>(request.Id);
            }
            invoice.InvoiceNumber = request.InvoiceNumber;
            invoice.InvoiceDate = request.InvoiceDate;
            invoice.DueDate = request.DueDate;
            invoice.VatRate = request.VatRate;
            invoice.PaidAt = request.PaidAt;
            invoice.UserId = request.UserId;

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
