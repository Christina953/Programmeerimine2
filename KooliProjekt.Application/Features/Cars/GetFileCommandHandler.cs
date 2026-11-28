using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Threading;
using System.Threading.Tasks;


namespace KooliProjekt.Application.Features.Cars
{
    public class GetFileCommandHandler : IRequestHandler<GetFileCommand, OperationResult<Stream>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IFileClient _fileClient;

        public GetFileCommandHandler(ApplicationDbContext context, IFileClient fileClient)
        {
            _dbContext = context;
            _fileClient = fileClient;
        }

        public async Task<OperationResult<Stream>> Handle(GetFileCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<Stream>();
            var carExists = await _dbContext.Cars
                .AnyAsync(car => car.Id == request.CarId);
            if (!carExists)
            {
                return result;
            }

            var fileStore = Path.Combine(FileStore.Cars, request.CarId.ToString());

            var file = await _fileClient.Get(request.FileName, fileStore);

            result.Value = file;
            return result;
        }
    }
}

