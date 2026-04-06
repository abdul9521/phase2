using Microsoft.EntityFrameworkCore;

namespace Group2Flight.Models
{
    public class FlightContext : DbContext
    {
        public FlightContext(DbContextOptions<FlightContext> options) : base(options) { }

        public DbSet<Flight> Flights { get; set; }
        public DbSet<Airline> Airlines { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Airline>().HasData(
                new Airline { AirlineId = 1, Name = "Delta Air Lines",    ImageName = "delta.png"     },
                new Airline { AirlineId = 2, Name = "United Airlines",    ImageName = "united.png"    },
                new Airline { AirlineId = 3, Name = "American Airlines",  ImageName = "american.png"  },
                new Airline { AirlineId = 4, Name = "Southwest Airlines", ImageName = "southwest.png" }
            );

            modelBuilder.Entity<Flight>().HasData(
                new Flight { FlightId = 1, FlightCode = "DL101", From = "Chicago",     To = "New York",
                    Date = new DateTime(2025,6,1), DepartureTime = new DateTime(2000,1,1,8,0,0),
                    ArrivalTime = new DateTime(2000,1,1,11,30,0), CabinType = "Economy",
                    AircraftType = "Boeing 737-800", Emission = 180, Price = 220m, AirlineId = 1 },
                new Flight { FlightId = 2, FlightCode = "UA205", From = "Chicago",     To = "Los Angeles",
                    Date = new DateTime(2025,6,1), DepartureTime = new DateTime(2000,1,1,9,15,0),
                    ArrivalTime = new DateTime(2000,1,1,12,45,0), CabinType = "Economy Plus",
                    AircraftType = "Airbus A320", Emission = 250, Price = 310m, AirlineId = 2 },
                new Flight { FlightId = 3, FlightCode = "AA312", From = "New York",    To = "Miami",
                    Date = new DateTime(2025,6,2), DepartureTime = new DateTime(2000,1,1,6,30,0),
                    ArrivalTime = new DateTime(2000,1,1,9,0,0), CabinType = "Business",
                    AircraftType = "Boeing 737 MAX 8", Emission = 160, Price = 580m, AirlineId = 3 },
                new Flight { FlightId = 4, FlightCode = "WN401", From = "Los Angeles", To = "Chicago",
                    Date = new DateTime(2025,6,2), DepartureTime = new DateTime(2000,1,1,14,0,0),
                    ArrivalTime = new DateTime(2000,1,1,19,30,0), CabinType = "Basic Economy",
                    AircraftType = "Boeing 737-700", Emission = 200, Price = 150m, AirlineId = 4 },
                new Flight { FlightId = 5, FlightCode = "DL550", From = "Miami",       To = "Chicago",
                    Date = new DateTime(2025,6,3), DepartureTime = new DateTime(2000,1,1,7,0,0),
                    ArrivalTime = new DateTime(2000,1,1,10,15,0), CabinType = "Economy",
                    AircraftType = "Airbus A321", Emission = 175, Price = 195m, AirlineId = 1 }
            );
        }
    }
}
