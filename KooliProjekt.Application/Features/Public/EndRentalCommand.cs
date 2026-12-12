using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class EndRentalCommand : IRequest<OperationResult<int>>, ITransactional
    {
        public int EndKilometers { get; set; }
    }
}