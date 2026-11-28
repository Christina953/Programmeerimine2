using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System.Collections.Generic;


namespace KooliProjekt.Application.Features.Cars
{
    public class ListFilesQuery : IRequest<OperationResult<IList<string>>>
    {
        public int CarId { get; set; }
    }
}
