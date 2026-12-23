using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Bookings
{
    public class ListBookingsQuery : IRequest<OperationResult<PagedResult<BookingAdminDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // --- Fikseeritud väärtus ---
        public int? UserId { get; set; }
        public int? CarId { get; set; }
        public string CarRegNumber { get; set; }

        // --- Vahemik ---
        public DateTime? StartFrom { get; set; }
        public DateTime? StartTo { get; set; }

        // --- Erijuhtum ---
        public bool? IsActive { get; set; }
        public bool? IsPaid { get; set; }
    }
}