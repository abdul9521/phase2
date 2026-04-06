using System.ComponentModel.DataAnnotations;

namespace Group2Flight.Models
{
    public class Airline
    {
        public int AirlineId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string ImageName { get; set; } = string.Empty;

        public ICollection<Flight> Flights { get; set; } = new List<Flight>();
    }
}
