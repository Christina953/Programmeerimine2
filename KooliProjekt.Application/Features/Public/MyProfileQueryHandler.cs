using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class MyProfileQueryHandler : IRequestHandler<MyProfileQuery, OperationResult<UserDto>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IUserProvider _userProvider;

        public MyProfileQueryHandler(ApplicationDbContext dbContext, IUserProvider userProvider)
        {
            _dbContext = dbContext;
            _userProvider = userProvider;
        }

        public async Task<OperationResult<UserDto>> Handle(MyProfileQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<UserDto>();

            // 1. Vaata käepaelalt, kes küsib
            var userId = _userProvider.GetUserId();
            if (userId == null)
            {
                return result.AddError("User not found.");
            }

            // 2. Võta ainult tema andmed
            result.Value = await _dbContext.Users
                .Where(user => user.Id == userId)
                .Select(user => new UserDto
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    Address = user.Address
                })
                .FirstOrDefaultAsync(cancellationToken);

            return result;
        }
    }
}