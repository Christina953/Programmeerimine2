using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Cars
{
    public class ListCarsQuery : IRequest<OperationResult<PagedResult<CarAdminDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // --- Fikseeritud väärtus ---
        public string RegNumber { get; set; }
        public string Brand { get; set; }
        public string FuelType { get; set; }
        public string BodyType { get; set; }
        public string Transmission { get; set; }
        public int? CarTypeId { get; set; }

        // --- Vahemik ---
        public int? YearFrom { get; set; }
        public int? YearTo { get; set; }
        public decimal? PricePerMinuteFrom { get; set; }
        public decimal? PricePerMinuteTo { get; set; }
        public int? SeatsFrom { get; set; }
        public int? SeatsTo { get; set; }

        // --- Erijuhtum ---
        public bool? IsAvailable { get; set; }
    }
}