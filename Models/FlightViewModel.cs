namespace Group2Flight.Models
{
    public class FlightViewModel
    {
        public IEnumerable<Flight> Flights { get; set; } = new List<Flight>();
        public IEnumerable<Airline> Airlines { get; set; } = new List<Airline>();

        // Static predefined lists
        public static readonly List<string> CabinTypes = new List<string>
        {
            "Basic Economy", "Economy", "Economy Plus", "Business"
        };

        public static readonly List<string> AircraftTypes = new List<string>
        {
            "Airbus A319", "Airbus A320", "Airbus A321", "Airbus A321neo",
            "Boeing 737-700", "Boeing 737-800", "Boeing 737 MAX 8", "Boeing 737 MAX 9"
        };

        // Active filter values - same pattern as ActiveConf/ActiveDiv in Ch9
        public string ActiveFrom    { get; set; } = string.Empty;
        public string ActiveTo      { get; set; } = string.Empty;
        public string ActiveDate    { get; set; } = string.Empty;
        public string ActiveCabin   { get; set; } = string.Empty;
        public string ActiveAirline { get; set; } = string.Empty;

        // City lists for dropdowns
        public List<string> FromCities { get; set; } = new List<string>();
        public List<string> ToCities   { get; set; } = new List<string>();

        // Selection count for nav badge
        public int SelectionCount { get; set; }

        // Signals edit mode in Airlines area
        public Flight? EditingFlight { get; set; }
    }
}
