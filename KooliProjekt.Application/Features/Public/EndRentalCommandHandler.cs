using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class EndRentalCommandHandler : IRequestHandler<EndRentalCommand, OperationResult<int>>
    {
        private const decimal VatRate = 24m;

        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public EndRentalCommandHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<int>> Handle(EndRentalCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<int>();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                return result.AddError("User not found.");
            }

            // 1. Leia minu käimasolev rent koos autoga (hinnad ja numbrimärk)
            var booking = await _dbContext.Bookings
                .Include(booking => booking.Car)
                .FirstOrDefaultAsync(booking => booking.UserId == userId && booking.EndTime == null, cancellationToken);

            // 2. Lõpeta rent
            var endTime = DateTime.Now;
            booking.EndTime = endTime;
            booking.EndKilometers = request.EndKilometers;

            // 3. Arvuta summa: minutid × minutihind + km × kilomeetrihind
            var minutes = (int)Math.Ceiling((endTime - booking.StartTime).TotalMinutes);
            var kilometers = request.EndKilometers - booking.StartKilometers;
            var amount = Math.Round(
                minutes * booking.Car.PricePerMinute + kilometers * booking.Car.PricePerKilometer, 2);
            var vatAmount = Math.Round(amount * VatRate / 100, 2);

            // 4. Loo arve koos ühe reaga
            var invoice = new Invoice
            {
                InvoiceNumber = "ARV-" + endTime.Year + "-" + booking.Id.ToString("D4"),
                InvoiceDate = endTime,
                DueDate = DateTime.Today.AddDays(1),
                UserId = booking.UserId,
                VatRate = VatRate,
                TotalAmount = amount,
                VatAmount = vatAmount,
                GrandTotal = amount + vatAmount,
                PaidAt = null,
                InvoiceLines = new List<InvoiceLine>
                {
                    new InvoiceLine
                    {
                        BookingId = booking.Id,
                        Description = "Renditeenus " + booking.Car.RegNumber,
                        Quantity = 1,
                        UnitPrice = amount,
                        LineTotal = amount
                    }
                }
            };

            _dbContext.Invoices.Add(invoice);

            // Üks salvestus: rendi muudatus + arve + arverida korraga
            await _dbContext.SaveChangesAsync(cancellationToken);

            result.Value = booking.Id;

            return result;
        }
    }
}