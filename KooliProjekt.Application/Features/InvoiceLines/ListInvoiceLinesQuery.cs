using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.InvoiceLines
{
    public class ListInvoiceLinesQuery : IRequest<OperationResult<PagedResult<InvoiceLineDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // --- Fikseeritud väärtus ---
        public int? InvoiceId { get; set; }
        public string Description { get; set; }

        // --- Vahemik ---
        public decimal? LineTotalFrom { get; set; }
        public decimal? LineTotalTo { get; set; }

        // --- Erijuhtum ---
        public bool? IsInvoicePaid { get; set; }
    }
}