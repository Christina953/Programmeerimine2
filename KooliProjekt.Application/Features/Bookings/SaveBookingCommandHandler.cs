using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Bookings
{
    public class SaveBookingCommandHandler : IRequestHandler<SaveBookingCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;
        public SaveBookingCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<OperationResult> Handle(SaveBookingCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var booking = new Booking();
            if (request.Id == 0)
            {
                _dbContext.Add(booking);
            }
            else
            {
                booking = await _dbContext.FindAsync<Booking>(request.Id);
            }
            booking.CarId = request.CarId;
            booking.UserId = request.UserId;
            booking.StartTime = request.StartTime;
            booking.EndTime = request.EndTime;
            booking.StartKilometers = request.StartKilometers;
            booking.EndKilometers = request.EndKilometers;

            await _dbContext.SaveChangesAsync();
            return result;
        }
    }
}
