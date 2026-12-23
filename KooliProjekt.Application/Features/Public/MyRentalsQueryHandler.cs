using System;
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

            result.Value = PagedResult<BookingDto>.Empty(request.PageSize);

            // ===== A) Garanteeritult tühi tulemus =====
            if (request.StartFrom > request.StartTo)
            {
                return result;
            }

            if (request.StartFrom > DateTime.Now)
            {
                return result;
            }

            // ===== B) Sõel: alati ainult minu sõidud, siis filtrid =====
            var query = _dbContext.Bookings
                .Where(booking => booking.UserId == userId);

            if (request.StartFrom.HasValue)
            {
                query = query.Where(booking => booking.StartTime >= request.StartFrom.Value);
            }

            if (request.StartTo.HasValue)
            {
                var startTo = request.StartTo.Value.AddDays(1);
                query = query.Where(booking => booking.StartTime < startTo);
            }

            if (request.IsActive.HasValue)
            {
                if (request.IsActive.Value)
                {
                    query = query.Where(booking => booking.EndTime == null);
                }
                else
                {
                    query = query.Where(booking => booking.EndTime != null);
                }
            }

            if (request.IsPaid.HasValue)
            {
                if (request.IsPaid.Value)
                {
                    query = query.Where(booking => _dbContext.Invoices
                        .Any(invoice => invoice.PaidAt != null && invoice.InvoiceLines.Any(line => line.BookingId == booking.Id)));
                }
                else
                {
                    query = query.Where(booking => !_dbContext.Invoices
                        .Any(invoice => invoice.PaidAt != null && invoice.InvoiceLines.Any(line => line.BookingId == booking.Id)));
                }
            }

            // ===== C) Järjesta, vali väljad, lehekülgedeks =====
            result.Value = await query
                .AsNoTracking()
                .Include(booking => booking.Car)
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