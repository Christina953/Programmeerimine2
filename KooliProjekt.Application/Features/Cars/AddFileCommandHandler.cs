using System.IO;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace KooliProjekt.Application.Features.Cars
{
    public class AddFileCommandHandler : IRequestHandler<AddFileCommand, OperationResult>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IFileClient _fileClient;

        public AddFileCommandHandler(ApplicationDbContext context, IFileClient fileClient)
        {
            _dbContext   = context;
            _fileClient = fileClient;
        }

        public async Task<OperationResult> Handle(AddFileCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var carExists = await _dbContext.Cars
                .AnyAsync(car => car.Id == request.CarId);
            if (!carExists)
            {
                return result.AddPropertyError("CarId", "Cannot find car with ID " + request.CarId);
            }

            var fileStore = Path.Combine(FileStore.Cars, request.CarId.ToString());

            await _fileClient.Save(request.FileName, fileStore, request.InputStream);

            return result;
        }
    }
}
