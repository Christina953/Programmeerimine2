using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.CarTypes
{
    public class ListCarTypesQuery : IRequest<OperationResult<PagedResult<CarTypeAdminDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // --- Fikseeritud väärtus ---
        public string Name { get; set; }

        // --- Erijuhtum ---
        public bool? HasCars { get; set; }
        public bool? HasAvailableCars { get; set; }
    }
}