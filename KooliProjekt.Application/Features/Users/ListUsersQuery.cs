using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Users
{
    public class ListUsersQuery : IRequest<OperationResult<PagedResult<UserAdminDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        // --- Fikseeritud väärtus ---
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }

        // --- Erijuhtum ---
        public bool? IsAdmin { get; set; }
        public bool? HasActiveRental { get; set; }
        public bool? HasUnpaidInvoices { get; set; }
    }
}