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

namespace KooliProjekt.Application.Features.Cars
{
    public class ListCarsQueryHandler : IRequestHandler<ListCarsQuery, OperationResult<PagedResult<CarAdminDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListCarsQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<CarAdminDto>>> Handle(ListCarsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<CarAdminDto>>();
            result.Value = PagedResult<CarAdminDto>.Empty(request.PageSize);

            // ===== A) Garanteeritult tühi tulemus: ära mine lattu =====
            if (request.CarTypeId <= 0)
            {
                return result;
            }

            if (request.YearFrom > request.YearTo
                || request.PricePerMinuteFrom > request.PricePerMinuteTo
                || request.SeatsFrom > request.SeatsTo)
            {
                return result;
            }

            if (request.YearFrom > DateTime.Now.Year)
            {
                return result;
            }

            // ===== B) Sõel: iga filter lisab Where-i ainult siis, kui see anti =====
            var query = _dbContext.Cars.AsQueryable();

            // Fikseeritud väärtused
            if (!string.IsNullOrWhiteSpace(request.RegNumber))
            {
                var regNumber = request.RegNumber.Trim();
                query = query.Where(car => car.RegNumber.Contains(regNumber));
            }

            if (!string.IsNullOrWhiteSpace(request.Brand))
            {
                var brand = request.Brand.Trim();
                query = query.Where(car => car.Brand.Contains(brand));
            }

            if (!string.IsNullOrWhiteSpace(request.FuelType))
            {
                query = query.Where(car => car.FuelType == request.FuelType);
            }

            if (!string.IsNullOrWhiteSpace(request.BodyType))
            {
                query = query.Where(car => car.BodyType == request.BodyType);
            }

            if (!string.IsNullOrWhiteSpace(request.Transmission))
            {
                query = query.Where(car => car.Transmission == request.Transmission);
            }

            if (request.CarTypeId.HasValue)
            {
                query = query.Where(car => car.CarTypeId == request.CarTypeId.Value);
            }

            // Vahemikud
            if (request.YearFrom.HasValue)
            {
                query = query.Where(car => car.Year >= request.YearFrom.Value);
            }

            if (request.YearTo.HasValue)
            {
                query = query.Where(car => car.Year <= request.YearTo.Value);
            }

            if (request.PricePerMinuteFrom.HasValue)
            {
                query = query.Where(car => car.PricePerMinute >= request.PricePerMinuteFrom.Value);
            }

            if (request.PricePerMinuteTo.HasValue)
            {
                query = query.Where(car => car.PricePerMinute <= request.PricePerMinuteTo.Value);
            }

            if (request.SeatsFrom.HasValue)
            {
                query = query.Where(car => car.Seats >= request.SeatsFrom.Value);
            }

            if (request.SeatsTo.HasValue)
            {
                query = query.Where(car => car.Seats <= request.SeatsTo.Value);
            }

            // Erijuhtum: vaba või rendis
            if (request.IsAvailable.HasValue)
            {
                if (request.IsAvailable.Value)
                {
                    query = query.Where(car => !_dbContext.Bookings.Any(booking => booking.CarId == car.Id && booking.EndTime == null));
                }
                else
                {
                    query = query.Where(car => _dbContext.Bookings.Any(booking => booking.CarId == car.Id && booking.EndTime == null));
                }
            }

            // ===== C) Lõpuks: järjesta, vali väljad, lehekülgedeks =====
            result.Value = await query
                .AsNoTracking()
                .OrderBy(car => car.Id)
                .Select(car => new CarAdminDto
                {
                    Id = car.Id,
                    Brand = car.Brand,
                    Model = car.Model,
                    Year = car.Year,
                    BodyType = car.BodyType,
                    FuelType = car.FuelType,
                    Transmission = car.Transmission,
                    Seats = car.Seats,
                    PricePerMinute = car.PricePerMinute,
                    PricePerKilometer = car.PricePerKilometer,
                    RegNumber = car.RegNumber,
                    CarTypeName = _dbContext.CarTypes
                        .Where(carType => carType.Id == car.CarTypeId)
                        .Select(carType => carType.Name)
                        .FirstOrDefault(),
                    IsAvailable = !_dbContext.Bookings.Any(booking => booking.CarId == car.Id && booking.EndTime == null)
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}