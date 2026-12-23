using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Bookings
{
    public class GetBookingQuery : IRequest<OperationResult<BookingAdminDto>>
    {
        public int Id { get; set; }
    }
}
