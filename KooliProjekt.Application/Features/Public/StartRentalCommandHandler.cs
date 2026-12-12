using System;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class StartRentalCommandHandler : IRequestHandler<StartRentalCommand, OperationResult<int>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public StartRentalCommandHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<int>> Handle(StartRentalCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<int>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                return result.AddError("User not found.");
            }

            var booking = new Booking
            {
                CarId = request.CarId,
                UserId = userId.Value,          // nn käepaelalt
                StartTime = DateTime.Now,       // süsteem paneb aja
                StartKilometers = request.StartKilometers,
                EndTime = null,
                EndKilometers = null
            };

            _dbContext.Bookings.Add(booking);
            await _dbContext.SaveChangesAsync(cancellationToken);

            result.Value = booking.Id;

            return result;
        }
    }
}