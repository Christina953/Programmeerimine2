using System.IO;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class CarPhotoQueryHandler : IRequestHandler<CarPhotoQuery, OperationResult<Stream>>
    {
        private readonly IFileClient _fileClient;

        public CarPhotoQueryHandler(IFileClient fileClient)
        {
            _fileClient = fileClient;
        }

        public async Task<OperationResult<Stream>> Handle(CarPhotoQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<Stream>();

            var fileStore = Path.Combine(FileStore.Cars, request.CarId.ToString());
            result.Value = await _fileClient.Get(request.FileName, fileStore);

            return result;
        }
    }
}