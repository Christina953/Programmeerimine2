using System;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class DeleteMyAccountCommandHandler : IRequestHandler<DeleteMyAccountCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public DeleteMyAccountCommandHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult> Handle(DeleteMyAccountCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                return result.AddError("User not found.");
            }

            var user = await _dbContext.FindAsync<User>(new object[] { userId.Value }, cancellationToken);

            // Anonüümseks: isikuandmed kaovad, sõidud ja arved jäävad
            user.FirstName = "Kustutatud";
            user.LastName = "kasutaja";
            user.Email = "deleted-" + user.Id + "@deleted.local";
            user.PhoneNumber = "";
            user.Address = null;
            user.IsAdmin = false;

            // Juhuslik parool, mida keegi ei tea: sisse logida enam ei saa
            user.PasswordHash = PasswordHelper.Hash(Guid.NewGuid().ToString());

            await _dbContext.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}
