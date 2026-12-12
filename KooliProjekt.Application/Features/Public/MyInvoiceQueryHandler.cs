using System.Threading;
using System.Linq;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class MyInvoiceQueryHandler : IRequestHandler<MyInvoiceQuery, OperationResult<InvoiceDto>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MyInvoiceQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<InvoiceDto>> Handle(MyInvoiceQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<InvoiceDto>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                return result.AddError("User not found.");
            }

            result.Value = await _dbContext.Invoices
                .AsNoTracking()
                .Include(invoice => invoice.User)
                .Include(invoice => invoice.InvoiceLines)
                .Where(invoice => invoice.UserId == userId
                    && invoice.InvoiceLines.Any(line => line.BookingId == request.BookingId))
                .Select(invoice => new InvoiceDto
                {
                    Id = invoice.Id,
                    InvoiceNumber = invoice.InvoiceNumber,
                    InvoiceDate = invoice.InvoiceDate,
                    DueDate = invoice.DueDate,
                    PaidAt = invoice.PaidAt,
                    CustomerFirstName = invoice.User.FirstName,
                    CustomerLastName = invoice.User.LastName,
                    CustomerAddress = invoice.User.Address,
                    CustomerPhoneNumber = invoice.User.PhoneNumber,
                    InvoiceLines = invoice.InvoiceLines.Select(line => new InvoiceLineDto
                    {
                        Id = line.Id,
                        BookingId = line.BookingId,
                        Description = line.Description,
                        Quantity = line.Quantity,
                        UnitPrice = line.UnitPrice,
                        LineTotal = line.LineTotal,
                        InvoiceId = line.InvoiceId
                    }).ToList(),
                    TotalAmount = invoice.TotalAmount,
                    VatRate = invoice.VatRate,
                    VatAmount = invoice.VatAmount,
                    GrandTotal = invoice.GrandTotal
                })
                .FirstOrDefaultAsync(cancellationToken);

            return result;
        }
    }
}