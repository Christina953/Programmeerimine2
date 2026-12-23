namespace KooliProjekt.Application.Dto
{
    public class CarTypeAdminDto : CarTypeDto
    {
        public int CarCount { get; set; }
        public int AvailableCarCount { get; set; }
    }
}