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

namespace KooliProjekt.Application.Features.Bookings
{
    internal class ListBookingsQueryHandler : IRequestHandler<ListBookingsQuery, OperationResult<PagedResult<BookingAdminDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListBookingsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<BookingAdminDto>>> Handle(ListBookingsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<BookingAdminDto>>();
            result.Value = PagedResult<BookingAdminDto>.Empty(request.PageSize);

            // ===== A) Garanteeritult tühi tulemus =====
            if (request.UserId <= 0 || request.CarId <= 0)
            {
                return result;
            }

            if (request.StartFrom > request.StartTo)
            {
                return result;
            }

            if (request.StartFrom > DateTime.Now)
            {
                return result;
            }

            // ===== B) Sõel =====
            var query = _dbContext.Bookings.AsQueryable();

            // Fikseeritud väärtused
            if (request.UserId.HasValue)
            {
                query = query.Where(booking => booking.UserId == request.UserId.Value);
            }

            if (request.CarId.HasValue)
            {
                query = query.Where(booking => booking.CarId == request.CarId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.CarRegNumber))
            {
                var regNumber = request.CarRegNumber.Trim();
                query = query.Where(booking => booking.Car.RegNumber.Contains(regNumber));
            }

            // Vahemik
            if (request.StartFrom.HasValue)
            {
                query = query.Where(booking => booking.StartTime >= request.StartFrom.Value);
            }

            if (request.StartTo.HasValue)
            {
                var startTo = request.StartTo.Value.AddDays(1);
                query = query.Where(booking => booking.StartTime < startTo);
            }

            // Erijuhtum: käimas või lõpetatud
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

            // Erijuhtum: makstud või mitte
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
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}