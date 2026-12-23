using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.InvoiceLines
{
    internal class ListInvoiceLinesQueryHandler : IRequestHandler<ListInvoiceLinesQuery, OperationResult<PagedResult<InvoiceLineDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListInvoiceLinesQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<InvoiceLineDto>>> Handle(ListInvoiceLinesQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<InvoiceLineDto>>();
            result.Value = PagedResult<InvoiceLineDto>.Empty(request.PageSize);

            // ===== A) Garanteeritult tühi tulemus =====
            if (request.InvoiceId <= 0)
            {
                return result;
            }

            if (request.LineTotalFrom > request.LineTotalTo || request.LineTotalTo < 0)
            {
                return result;
            }

            // ===== B) Sõel =====
            var query = _dbContext.InvoiceLines.AsQueryable();

            if (request.InvoiceId.HasValue)
            {
                query = query.Where(line => line.InvoiceId == request.InvoiceId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Description))
            {
                var description = request.Description.Trim();
                query = query.Where(line => line.Description.Contains(description));
            }

            if (request.LineTotalFrom.HasValue)
            {
                query = query.Where(line => line.LineTotal >= request.LineTotalFrom.Value);
            }

            if (request.LineTotalTo.HasValue)
            {
                query = query.Where(line => line.LineTotal <= request.LineTotalTo.Value);
            }

            if (request.IsInvoicePaid.HasValue)
            {
                if (request.IsInvoicePaid.Value)
                {
                    query = query.Where(line => _dbContext.Invoices.Any(invoice => invoice.Id == line.InvoiceId && invoice.PaidAt != null));
                }
                else
                {
                    query = query.Where(line => _dbContext.Invoices.Any(invoice => invoice.Id == line.InvoiceId && invoice.PaidAt == null));
                }
            }

            // ===== C) Järjesta, vali väljad, lehekülgedeks =====
            result.Value = await query
                .AsNoTracking()
                .OrderBy(line => line.InvoiceId)
                .ThenBy(line => line.Id)
                .Select(line => new InvoiceLineDto
                {
                    Id = line.Id,
                    BookingId = line.BookingId,
                    Description = line.Description,
                    Quantity = line.Quantity,
                    UnitPrice = line.UnitPrice,
                    LineTotal = line.LineTotal,
                    InvoiceId = line.InvoiceId
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}