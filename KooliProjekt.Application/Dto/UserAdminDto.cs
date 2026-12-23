namespace KooliProjekt.Application.Dto
{
    public class UserAdminDto : UserDto
    {
        public bool IsAdmin { get; set; }
        public bool HasActiveRental { get; set; }
        public decimal UnpaidAmount { get; set; }
    }
}