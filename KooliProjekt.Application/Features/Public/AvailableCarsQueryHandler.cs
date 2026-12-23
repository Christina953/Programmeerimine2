using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class AvailableCarsQueryHandler : IRequestHandler<AvailableCarsQuery, OperationResult<PagedResult<CarDto>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IFileClient _fileClient;

        public AvailableCarsQueryHandler(ApplicationDbContext dbContext, IFileClient fileClient)
        {
            _dbContext = dbContext;
            _fileClient = fileClient;
        }

        public async Task<OperationResult<PagedResult<CarDto>>> Handle(AvailableCarsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<CarDto>>();
            result.Value = PagedResult<CarDto>.Empty(request.PageSize);

            // ===== A) Garanteeritult tühi tulemus =====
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

            // ===== B) Sõel: alati ainult vabad autod, siis kliendi filtrid =====
            var query = _dbContext.Cars
                .Where(car => !_dbContext.Bookings.Any(booking => booking.CarId == car.Id && booking.EndTime == null));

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

            // ===== C) Järjesta, vali väljad, lehekülgedeks =====
            result.Value = await query
                .OrderBy(car => car.Id)
                .Select(car => new CarDto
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
                    PricePerKilometer = car.PricePerKilometer
                })
                .GetPagedAsync(request.Page, request.PageSize);

            // ===== D) Iga auto juurde tema piltide nimekiri =====
            foreach (var car in result.Value.Results)
            {
                var fileStore = Path.Combine(FileStore.Cars, car.Id.ToString());
                car.Photos = await _fileClient.List(fileStore);
            }

            return result;
        }
    }
}