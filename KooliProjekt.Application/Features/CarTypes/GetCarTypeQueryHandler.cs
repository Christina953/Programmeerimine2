using System.Threading;
using System.Linq;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace KooliProjekt.Application.Features.CarTypes
{
    public class GetCarTypeQueryHandler : IRequestHandler<GetCarTypeQuery, OperationResult<CarTypeAdminDto>>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetCarTypeQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<CarTypeAdminDto>> Handle(GetCarTypeQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<CarTypeAdminDto>();
            result.Value = await _dbContext.CarTypes
            .AsNoTracking()
                .Where(cartype => cartype.Id == request.Id)
                .Select(cartype => new CarTypeAdminDto
                {
                    Id = cartype.Id,
                    Name = cartype.Name,
                    CarCount = _dbContext.Cars.Count(car => car.CarTypeId == cartype.Id),
                    AvailableCarCount = _dbContext.Cars.Count(car => car.CarTypeId == cartype.Id
                        && !_dbContext.Bookings.Any(booking => booking.CarId == car.Id && booking.EndTime == null))
                })
                .FirstOrDefaultAsync(cancellationToken);


            return result;
        }
    }
}
