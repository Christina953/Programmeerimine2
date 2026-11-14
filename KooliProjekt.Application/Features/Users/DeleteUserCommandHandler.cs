using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Users
{
    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public DeleteUserCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var userExists = await _dbContext.Users
                .AnyAsync(user => user.Id == request.Id, cancellationToken);
            if (!userExists)
            {
                return result.AddError("Cannot delete user with ID " + request.Id + ": user not found");
            }

            var hasBookings = await _dbContext.Bookings
                 .AnyAsync(booking => booking.UserId == request.Id, cancellationToken);

            var hasInvoices = await _dbContext.Invoices
                 .AnyAsync(invoice => invoice.UserId == request.Id, cancellationToken);
            if (hasBookings || hasInvoices)
            {
                return result.AddError("Cannot delete user with ID " + request.Id + " because of booking or invoice history");
            }

            await _dbContext.Users
                .Where(user => user.Id == request.Id)
                .ExecuteDeleteAsync(cancellationToken);

            return result;
        }
    }

}
