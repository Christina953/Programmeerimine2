namespace KooliProjekt.Application.Dto
{
    public class BookingAdminDto : BookingDto
    {
        public int UserId { get; set; }
        public string UserFullName { get; set; }
        public string UserPhoneNumber { get; set; }
    }
}