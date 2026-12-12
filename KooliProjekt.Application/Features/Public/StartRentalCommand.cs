using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class StartRentalCommand : IRequest<OperationResult<int>>, ITransactional
    {
        public int CarId { get; set; }
        public int StartKilometers { get; set; }
    }
}