using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class MyRentalsQueryHandler : IRequestHandler<MyRentalsQuery, OperationResult<PagedResult<BookingDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MyRentalsQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<PagedResult<BookingDto>>> Handle(MyRentalsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<BookingDto>>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                return result.AddError("User not found.");
            }

            result.Value = await _dbContext.Bookings
                .AsNoTracking()
                .Include(booking => booking.Car)
                .Where(booking => booking.UserId == userId)            // ← ainult minu sõidud
                .OrderByDescending(booking => booking.StartTime)
                .Select(booking => new BookingDto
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
                    // Arve, mille ridade hulgas on see sõit
                    TotalAmount = _dbContext.Invoices
                        .Where(invoice => invoice.InvoiceLines.Any(line => line.BookingId == booking.Id))
                        .Select(invoice => (decimal?)invoice.GrandTotal)
                        .FirstOrDefault(),
                    PaidAt = _dbContext.Invoices
                        .Where(invoice => invoice.InvoiceLines.Any(line => line.BookingId == booking.Id))
                        .Select(invoice => invoice.PaidAt)
                        .FirstOrDefault()
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}