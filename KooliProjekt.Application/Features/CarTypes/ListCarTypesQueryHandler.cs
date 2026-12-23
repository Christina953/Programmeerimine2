using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.CarTypes
{
    internal class ListCarTypesQueryHandler : IRequestHandler<ListCarTypesQuery, OperationResult<PagedResult<CarTypeAdminDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListCarTypesQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<CarTypeAdminDto>>> Handle(ListCarTypesQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<CarTypeAdminDto>>();
            result.Value = PagedResult<CarTypeAdminDto>.Empty(request.PageSize);

            // ===== A) Garanteeritult tühi: nimi on pikem kui lubatud (max 50) =====
            if (request.Name != null && request.Name.Trim().Length > 50)
            {
                return result;
            }

            // ===== B) Sõel =====
            var query = _dbContext.CarTypes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var name = request.Name.Trim();
                query = query.Where(carType => carType.Name.Contains(name));
            }

            // Erijuhtum: kas tüübil on autosid
            if (request.HasCars.HasValue)
            {
                if (request.HasCars.Value)
                {
                    query = query.Where(carType => _dbContext.Cars.Any(car => car.CarTypeId == carType.Id));
                }
                else
                {
                    query = query.Where(carType => !_dbContext.Cars.Any(car => car.CarTypeId == carType.Id));
                }
            }

            // Erijuhtum: kas tüübil on praegu vabu autosid
            if (request.HasAvailableCars.HasValue)
            {
                if (request.HasAvailableCars.Value)
                {
                    query = query.Where(carType => _dbContext.Cars.Any(car => car.CarTypeId == carType.Id
                        && !_dbContext.Bookings.Any(booking => booking.CarId == car.Id && booking.EndTime == null)));
                }
                else
                {
                    query = query.Where(carType => !_dbContext.Cars.Any(car => car.CarTypeId == carType.Id
                        && !_dbContext.Bookings.Any(booking => booking.CarId == car.Id && booking.EndTime == null)));
                }
            }

            // ===== C) Järjesta, vali väljad, lehekülgedeks =====
            result.Value = await query
                .AsNoTracking()
                .OrderBy(carType => carType.Id)
                .Select(carType => new CarTypeAdminDto
                {
                    Id = carType.Id,
                    Name = carType.Name,
                    CarCount = _dbContext.Cars.Count(car => car.CarTypeId == carType.Id),
                    AvailableCarCount = _dbContext.Cars.Count(car => car.CarTypeId == carType.Id
                        && !_dbContext.Bookings.Any(booking => booking.CarId == car.Id && booking.EndTime == null))
                })
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}