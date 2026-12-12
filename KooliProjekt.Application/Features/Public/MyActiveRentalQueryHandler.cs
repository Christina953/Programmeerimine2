using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class MyActiveRentalQueryHandler : IRequestHandler<MyActiveRentalQuery, OperationResult<ActiveRentalDto>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MyActiveRentalQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<ActiveRentalDto>> Handle(MyActiveRentalQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<ActiveRentalDto>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                return result.AddError("User not found.");
            }

            result.Value = await _dbContext.Bookings
                .AsNoTracking()
                .Include(booking => booking.Car)
                .Where(booking => booking.UserId == userId && booking.EndTime == null)   // minu + käimas
                .Select(booking => new ActiveRentalDto
                {
                    BookingId = booking.Id,
                    CarId = booking.CarId,
                    CarBrand = booking.Car.Brand,
                    CarModel = booking.Car.Model,
                    CarRegNumber = booking.Car.RegNumber,
                    StartTime = booking.StartTime,
                    StartKilometers = booking.StartKilometers,
                    PricePerMinute = booking.Car.PricePerMinute,
                    PricePerKilometer = booking.Car.PricePerKilometer
                })
                .FirstOrDefaultAsync(cancellationToken);

            return result;
        }
    }
}