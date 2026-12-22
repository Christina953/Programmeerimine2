using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Features.Public;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

public class AvailableCarsQueryHandler : IRequestHandler<AvailableCarsQuery, OperationResult<PagedResult<CarDto>>>
{
    private readonly ApplicationDbContext _dbContext;
    private readonly IFileClient _fileClient;

    public AvailableCarsQueryHandler(ApplicationDbContext dbContext, IFileClient fileClient)
    {
        _dbContext = dbContext;
        _fileClient = fileClient;
    }

    public async Task<OperationResult<PagedResult<CarDto>>> Handle(AvailableCarsQuery request, CancellationToken cancellationToken)
    {
        var result = new OperationResult<PagedResult<CarDto>>();

        result.Value = await _dbContext.Cars
            // Vaba auto: sellel pole ühtegi broneeringut, mis on veel käimas
            .Where(car => !_dbContext.Bookings.Any(booking => booking.CarId == car.Id && booking.EndTime == null))
            .OrderBy(car => car.Id)
            .Select(car => new CarDto
            {
                Id = car.Id,
                Brand = car.Brand,
                Model = car.Model,
                Year = car.Year,
                BodyType = car.BodyType,
                FuelType = car.FuelType,
                Transmission = car.Transmission,
                Seats = car.Seats,
                PricePerMinute = car.PricePerMinute,
                PricePerKilometer = car.PricePerKilometer
            })
            .GetPagedAsync(request.Page, request.PageSize);
        // Iga auto juurde tema piltide nimekiri
        foreach (var car in result.Value.Results)
        {
            var fileStore = Path.Combine(FileStore.Cars, car.Id.ToString());
            car.Photos = await _fileClient.List(fileStore);
        }

        return result;
    }
}