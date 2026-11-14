using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Infrastructure.Security;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Features.Users
{
    public class SaveUserCommandHandler : IRequestHandler<SaveUserCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;
        public SaveUserCommandHandler(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<OperationResult> Handle(SaveUserCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var emailTaken = await _dbContext.Users
                .AnyAsync(user => user.Email == request.Email && user.Id != request.Id, cancellationToken);
            if (emailTaken)
            {
                result.AddPropertyError("Email", "Email is already in use.");
                return result;
            }

            if (request.Id == 0 && string.IsNullOrWhiteSpace(request.Password))
            {
                return result.AddPropertyError("Password", "Password is mandatory for a new user");
            }

            var user = new User();
            if (request.Id == 0)
            {
                _dbContext.Users.Add(user);
            }
            else
            {
                user = await _dbContext
                    .FindAsync<User>(request.Id);
            }
            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.Email = request.Email;
            user.PhoneNumber = request.PhoneNumber;
            user.Address = request.Address;

            if (!string.IsNullOrWhiteSpace(request.Password))
            {
                user.PasswordHash = PasswordHelper.HashPassword(request.Password, request.Email);
            }
            await _dbContext.SaveChangesAsync(cancellationToken);
            return result;
        }

    }
}
