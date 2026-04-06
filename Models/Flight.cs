using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Group2Flight.Models
{
    public class Flight
    {
        public int FlightId { get; set; }

        [Required]
        public string FlightCode { get; set; } = string.Empty;

        [Required]
        public string From { get; set; } = string.Empty;

        [Required]
        public string To { get; set; } = string.Empty;

        [Required]
        public DateTime Date { get; set; }

        [Required]
        public DateTime DepartureTime { get; set; }

        [Required]
        public DateTime ArrivalTime { get; set; }

        [Required]
        public string CabinType { get; set; } = string.Empty;

        [Required]
        public string AircraftType { get; set; } = string.Empty;

        public int Emission { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        public int AirlineId { get; set; }
        public Airline? Airline { get; set; }
    }
}
