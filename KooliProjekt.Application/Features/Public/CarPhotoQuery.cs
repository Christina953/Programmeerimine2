using System.IO;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class CarPhotoQuery : IRequest<OperationResult<Stream>>
    {
        public int CarId { get; set; }
        public string FileName { get; set; }
    }
}
