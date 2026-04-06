using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Group2Flight.Models;

namespace Group2Flight.Areas.Airlines.Controllers
{
    [Area("Airlines")]
    public class FlightsController : Controller
    {
        private FlightContext context;

        public FlightsController(FlightContext ctx)
        {
            context = ctx;
        }

        // GET: Airlines/Flights/Index
        public IActionResult Index()
        {
            var model = new FlightViewModel
            {
                Flights  = context.Flights.Include(f => f.Airline).ToList(),
                Airlines = context.Airlines.ToList()
            };
            return View(model);
        }

        // POST: Airlines/Flights/Add - PRG
        [HttpPost]
        public IActionResult Add(Flight flight, string DepartureTime, string ArrivalTime)
        {
            // Parse time strings into DateTime
            flight.DepartureTime = Convert.ToDateTime(DepartureTime);
            flight.ArrivalTime   = Convert.ToDateTime(ArrivalTime);

            context.Flights.Add(flight);
            context.SaveChanges();
            TempData["message"] = $"Flight {flight.FlightCode} has been added.";
            return RedirectToAction("Index"); // PRG
        }

        // GET: Airlines/Flights/Edit/5
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var flight = context.Flights.Find(id);
            if (flight == null) return NotFound();

            var model = new FlightViewModel
            {
                Flights       = context.Flights.Include(f => f.Airline).ToList(),
                Airlines      = context.Airlines.ToList(),
                EditingFlight = flight
            };
            return View("Index", model);
        }

        // POST: Airlines/Flights/Edit - PRG
        [HttpPost]
        public IActionResult Edit(Flight flight, string DepartureTime, string ArrivalTime)
        {
            // Parse time strings into DateTime
            flight.DepartureTime = Convert.ToDateTime(DepartureTime);
            flight.ArrivalTime   = Convert.ToDateTime(ArrivalTime);

            context.Flights.Update(flight);
            context.SaveChanges();
            TempData["message"] = $"Flight {flight.FlightCode} has been updated.";
            return RedirectToAction("Index"); // PRG
        }

        // POST: Airlines/Flights/Delete/5 - PRG
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var flight = context.Flights.Find(id);
            if (flight != null)
            {
                context.Flights.Remove(flight);
                context.SaveChanges();
                TempData["message"] = $"Flight {flight.FlightCode} has been deleted.";
            }
            return RedirectToAction("Index"); // PRG
        }
    }
}
