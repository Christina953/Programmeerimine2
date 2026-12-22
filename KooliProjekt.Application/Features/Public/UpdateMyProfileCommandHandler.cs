using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class UpdateMyProfileCommandHandler : IRequestHandler<UpdateMyProfileCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public UpdateMyProfileCommandHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(UpdateMyProfileCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                return result.AddError("User not found.");
            }

            // Võta laost MINU kasutaja (Id käepaelalt)
            var user = await _dbContext.FindAsync<User>(new object[] { userId.Value }, cancellationToken);

            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.Email = request.Email;
            user.PhoneNumber = request.PhoneNumber;
            user.Address = request.Address;

            // Parool muutub ainult siis, kui uus anti
            if (!string.IsNullOrWhiteSpace(request.Password))
            {
                user.PasswordHash = PasswordHelper.Hash(request.Password);
            }

            // IsAdmin-i ei puutu: see jääb täpselt selliseks, nagu oli

            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}