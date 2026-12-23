using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;

namespace KooliProjekt.Application.Features.Bookings
{
    public class GetBookingQueryHandler : IRequestHandler<GetBookingQuery, OperationResult<BookingAdminDto>>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetBookingQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<BookingAdminDto>> Handle(GetBookingQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<BookingAdminDto>();
            result.Value = await _dbContext.Bookings
                .AsNoTracking()
                .Include(booking => booking.Car)
                .Where(booking => booking.Id == request.Id)
                .Select(booking => new BookingAdminDto
                {
                    Id = booking.Id,
                    CarId = booking.CarId,
                    CarBrand = booking.Car.Brand,
                    CarModel = booking.Car.Model,
                    CarRegNumber = booking.Car.RegNumber,
                    StartTime = booking.StartTime,
                    EndTime = booking.EndTime,
                    StartKilometers = booking.StartKilometers,
                    EndKilometers = booking.EndKilometers,
                    TotalAmount = _dbContext.Invoices
                        .Where(invoice => invoice.InvoiceLines.Any(line => line.BookingId == booking.Id))
                        .Select(invoice => (decimal?)invoice.GrandTotal)
                        .FirstOrDefault(),
                    PaidAt = _dbContext.Invoices
                        .Where(invoice => invoice.InvoiceLines.Any(line => line.BookingId == booking.Id))
                        .Select(invoice => invoice.PaidAt)
                        .FirstOrDefault(),
                    UserId = booking.UserId,
                    UserFullName = booking.User.FirstName + " " + booking.User.LastName,
                    UserPhoneNumber = booking.User.PhoneNumber
                })           
                .FirstOrDefaultAsync(cancellationToken);

            return result;
        }
    }
}
