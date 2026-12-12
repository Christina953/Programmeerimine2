using System;

namespace KooliProjekt.Application.Dto
{
    public class ActiveRentalDto
    {
        public int BookingId { get; set; }
        public int CarId { get; set; }
        public string CarBrand { get; set; }
        public string CarModel { get; set; }
        public string CarRegNumber { get; set; }
        public DateTime StartTime { get; set; }
        public int StartKilometers { get; set; }
        public decimal PricePerMinute { get; set; }
        public decimal PricePerKilometer { get; set; }

        // nn. taksomeeter: arvutatakse iga kord, kui küsitakse
        public int MinutesSoFar => (int)Math.Ceiling((DateTime.Now - StartTime).TotalMinutes);
        public decimal TimeCostSoFar => Math.Round(MinutesSoFar * PricePerMinute, 2);
    }
}