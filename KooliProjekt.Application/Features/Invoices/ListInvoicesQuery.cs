using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Invoices
{
    public class ListInvoicesQuery : IRequest<OperationResult<PagedResult<InvoiceListDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // --- Fikseeritud väärtus ---
        public int? UserId { get; set; }
        public string InvoiceNumber { get; set; }
        public string LineDescription { get; set; }

        // --- Vahemik ---
        public DateTime? InvoiceDateFrom { get; set; }
        public DateTime? InvoiceDateTo { get; set; }
        public decimal? GrandTotalFrom { get; set; }
        public decimal? GrandTotalTo { get; set; }

        // --- Erijuhtum ---
        public bool? IsPaid { get; set; }
        public bool? IsOverdue { get; set; }
    }
}