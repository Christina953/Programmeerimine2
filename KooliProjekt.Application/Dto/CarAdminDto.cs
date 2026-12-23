namespace KooliProjekt.Application.Dto
{
    public class CarAdminDto : CarDto
    {
        public string RegNumber { get; set; }
        public string CarTypeName { get; set; }
        public bool IsAvailable { get; set; }
    }
}