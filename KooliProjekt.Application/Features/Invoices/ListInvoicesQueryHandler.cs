using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Invoices
{
    internal class ListInvoicesQueryHandler : IRequestHandler<ListInvoicesQuery, OperationResult<PagedResult<InvoiceListDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListInvoicesQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<InvoiceListDto>>> Handle(ListInvoicesQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<InvoiceListDto>>();
            result.Value = PagedResult<InvoiceListDto>.Empty(request.PageSize);

            // ===== A) Garanteeritult tühi tulemus =====
            if (request.UserId <= 0)
            {
                return result;
            }

            if (request.InvoiceDateFrom > request.InvoiceDateTo
                || request.GrandTotalFrom > request.GrandTotalTo)
            {
                return result;
            }

            if (request.InvoiceDateFrom > DateTime.Now)
            {
                return result;
            }

            if (request.GrandTotalTo < 0)
            {
                return result;
            }

            // ===== B) Sõel =====
            var query = _dbContext.Invoices.AsQueryable();

            // Fikseeritud väärtused
            if (request.UserId.HasValue)
            {
                query = query.Where(invoice => invoice.UserId == request.UserId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.InvoiceNumber))
            {
                var invoiceNumber = request.InvoiceNumber.Trim();
                query = query.Where(invoice => invoice.InvoiceNumber.Contains(invoiceNumber));
            }

            if (!string.IsNullOrWhiteSpace(request.LineDescription))
            {
                var lineDescription = request.LineDescription.Trim();
                query = query.Where(invoice => invoice.InvoiceLines.Any(line => line.Description.Contains(lineDescription)));
            }

            // Vahemikud
            if (request.InvoiceDateFrom.HasValue)
            {
                query = query.Where(invoice => invoice.InvoiceDate >= request.InvoiceDateFrom.Value);
            }

            if (request.InvoiceDateTo.HasValue)
            {
                var invoiceDateTo = request.InvoiceDateTo.Value.AddDays(1);
                query = query.Where(invoice => invoice.InvoiceDate < invoiceDateTo);
            }

            if (request.GrandTotalFrom.HasValue)
            {
                query = query.Where(invoice => invoice.GrandTotal >= request.GrandTotalFrom.Value);
            }

            if (request.GrandTotalTo.HasValue)
            {
                query = query.Where(invoice => invoice.GrandTotal <= request.GrandTotalTo.Value);
            }

            // Erijuhtum: makstud või mitte
            if (request.IsPaid.HasValue)
            {
                if (request.IsPaid.Value)
                {
                    query = query.Where(invoice => invoice.PaidAt != null);
                }
                else
                {
                    query = query.Where(invoice => invoice.PaidAt == null);
                }
            }

            // Erijuhtum: tähtaja ületanud (maksmata JA tähtaeg möödas)
            if (request.IsOverdue.HasValue)
            {
                var today = DateTime.Today;

                if (request.IsOverdue.Value)
                {
                    query = query.Where(invoice => invoice.PaidAt == null && invoice.DueDate < today);
                }
                else
                {
                    query = query.Where(invoice => invoice.PaidAt != null || invoice.DueDate >= today);
                }
            }

            // ===== C) Järjesta, vali väljad, lehekülgedeks =====
            result.Value = await query
                .AsNoTracking()
                .OrderByDescending(invoice => invoice.InvoiceDate)
                .Select(invoice => new InvoiceListDto
                {
                    Id = invoice.Id,
                    InvoiceNumber = invoice.InvoiceNumber,
                    InvoiceDate = invoice.InvoiceDate,
                    GrandTotal = invoice.GrandTotal,
                    PaidAt = invoice.PaidAt,
                    UserId = invoice.UserId,
                    CustomerFullName = invoice.User.FirstName + " " + invoice.User.LastName,
                    DueDate = invoice.DueDate
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}