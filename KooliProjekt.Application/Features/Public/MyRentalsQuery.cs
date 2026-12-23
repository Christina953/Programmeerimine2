using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class MyRentalsQuery : IRequest<OperationResult<PagedResult<BookingDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // --- Vahemik ---
        public DateTime? StartFrom { get; set; }
        public DateTime? StartTo { get; set; }

        // --- Erijuhtum ---
        public bool? IsActive { get; set; }
        public bool? IsPaid { get; set; }
    }
}