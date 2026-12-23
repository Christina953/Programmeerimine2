using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Cars
{
    public class GetCarQueryHandler : IRequestHandler<GetCarQuery, OperationResult<CarAdminDto>>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetCarQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<CarAdminDto>> Handle(GetCarQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<CarAdminDto>();
            result.Value = await _dbContext.Cars
                .AsNoTracking()
                .Where(car => car.Id == request.Id)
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
                .FirstOrDefaultAsync(cancellationToken); 
            
           
            return result;
        }
    }
}
