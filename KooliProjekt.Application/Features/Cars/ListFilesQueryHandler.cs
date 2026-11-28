using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;


namespace KooliProjekt.Application.Features.Cars
{
    public class ListFilesQueryHandler : IRequestHandler<ListFilesQuery, OperationResult<IList<string>>>
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IFileClient _fileClient;

        public ListFilesQueryHandler(ApplicationDbContext context, IFileClient fileClient)
        {
            _dbContext = context;
            _fileClient = fileClient;
        }

        public async Task<OperationResult<IList<string>>> Handle(ListFilesQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<IList<string>>();
            var carExists = await _dbContext.Cars
                .AnyAsync(car => car.Id == request.CarId);
            if (!carExists)
            {
                return result;
            }

            var fileStore = Path.Combine(FileStore.Cars, request.CarId.ToString());

            var files = await _fileClient.List(fileStore);

            result.Value = files;
            return result;
        }
    }
}
