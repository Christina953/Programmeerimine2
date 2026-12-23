using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Users
{
    internal class ListUsersQueryHandler : IRequestHandler<ListUsersQuery, OperationResult<PagedResult<UserAdminDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListUsersQueryHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<OperationResult<PagedResult<UserAdminDto>>> Handle(ListUsersQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<UserAdminDto>>();
            result.Value = PagedResult<UserAdminDto>.Empty(request.PageSize);

            // ===== A) Garanteeritult tühi tulemus =====
            // E-postis ei saa olla tühikut (validaator ei luba)
            if (!string.IsNullOrWhiteSpace(request.Email) && request.Email.Trim().Contains(' '))
            {
                return result;
            }

            // Telefoninumbris ei saa olla tähti (validaator ei luba)
            if (!string.IsNullOrWhiteSpace(request.PhoneNumber) && request.PhoneNumber.Any(char.IsLetter))
            {
                return result;
            }

            // ===== B) Sõel =====
            var query = _dbContext.Users.AsQueryable();

            // Fikseeritud väärtused
            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var name = request.Name.Trim();
                query = query.Where(user => (user.FirstName + " " + user.LastName).Contains(name));
            }

            if (!string.IsNullOrWhiteSpace(request.Email))
            {
                var email = request.Email.Trim();
                query = query.Where(user => user.Email.Contains(email));
            }

            if (!string.IsNullOrWhiteSpace(request.PhoneNumber))
            {
                var phoneNumber = request.PhoneNumber.Trim();
                query = query.Where(user => user.PhoneNumber.Contains(phoneNumber));
            }

            // Erijuhtum: admin või klient
            if (request.IsAdmin.HasValue)
            {
                query = query.Where(user => user.IsAdmin == request.IsAdmin.Value);
            }

            // Erijuhtum: kellel on praegu rent käimas
            if (request.HasActiveRental.HasValue)
            {
                if (request.HasActiveRental.Value)
                {
                    query = query.Where(user => _dbContext.Bookings.Any(booking => booking.UserId == user.Id && booking.EndTime == null));
                }
                else
                {
                    query = query.Where(user => !_dbContext.Bookings.Any(booking => booking.UserId == user.Id && booking.EndTime == null));
                }
            }

            // Erijuhtum: kellel on maksmata arveid
            if (request.HasUnpaidInvoices.HasValue)
            {
                if (request.HasUnpaidInvoices.Value)
                {
                    query = query.Where(user => _dbContext.Invoices.Any(invoice => invoice.UserId == user.Id && invoice.PaidAt == null));
                }
                else
                {
                    query = query.Where(user => !_dbContext.Invoices.Any(invoice => invoice.UserId == user.Id && invoice.PaidAt == null));
                }
            }

            // ===== C) Järjesta, vali väljad, lehekülgedeks =====
            result.Value = await query
                .AsNoTracking()
                .OrderBy(user => user.Id)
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
                .GetPagedAsync(request.Page, request.PageSize);

            return result;
        }
    }
}