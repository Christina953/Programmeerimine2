using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Bookings
{
    public class DeleteBookingCommandHandler : IRequestHandler<DeleteBookingCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;

        public DeleteBookingCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult> Handle(DeleteBookingCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var hasInvoiceLines = await _dbContext.InvoiceLines
                .AnyAsync(invoiceLine => invoiceLine.BookingId == request.Id, cancellationToken);

            if (hasInvoiceLines)
            {
                return result.AddError("Cannot delete booking with ID " + request.Id + " because of existing invoice");
            }

            await _dbContext.Bookings
                .Where(booking => booking.Id == request.Id)
                .ExecuteDeleteAsync(cancellationToken);

            return result;
        }
    }
}
