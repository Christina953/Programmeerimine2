using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Users
{
    public class GetUserQueryHandler : IRequestHandler<GetUserQuery, OperationResult<UserAdminDto>>
    {
        private readonly ApplicationDbContext _dbContext;

        public GetUserQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<UserAdminDto>> Handle(GetUserQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<UserAdminDto>();
            result.Value = await _dbContext.Users
                .AsNoTracking()
                .Where(user => user.Id == request.Id)
                .Select(user => new UserAdminDto
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    Address = user.Address,
                    PhoneNumber = user.PhoneNumber,
                    IsAdmin = user.IsAdmin,
                    HasActiveRental = _dbContext.Bookings
                        .Any(booking => booking.UserId == user.Id && booking.EndTime == null),
                    UnpaidAmount = _dbContext.Invoices
                        .Where(invoice => invoice.UserId == user.Id && invoice.PaidAt == null)
                        .Sum(invoice => (decimal?)invoice.GrandTotal) ?? 0
                })
                .FirstOrDefaultAsync(cancellationToken);

            return result;
        }
    }
}
