using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Group2Flight.Models;

namespace Group2Flight.Controllers
{
    public class HomeController : Controller
    {
        private FlightContext context;

        public HomeController(FlightContext ctx)
        {
            context = ctx;
        }

        // GET: Home/Index
        [HttpGet]
        public IActionResult Index()
        {
            var session    = new FlightSession(HttpContext.Session);
            var cookies    = new FlightCookies(Request.Cookies);
            string[] ids   = cookies.GetSelectedIds();

            // Set default date on first visit
            if (string.IsNullOrEmpty(session.GetActiveDate()))
                session.SetActiveDate(DateTime.Today.AddDays(1).ToString("MM/dd/yyyy"));

            // Build ViewModel from session - same pattern as Ch9
            var model = new FlightViewModel();
            model.ActiveFrom    = session.GetActiveFrom();
            model.ActiveTo      = session.GetActiveTo();
            model.ActiveDate    = session.GetActiveDate();
            model.ActiveCabin   = session.GetActiveCabin();
            model.ActiveAirline = session.GetActiveAirline();
            model.Airlines      = context.Airlines.ToList();
            model.SelectionCount = ids.Length;

            // Populate city dropdowns from DB
            foreach (var f in context.Flights.ToList())
            {
                if (!model.FromCities.Contains(f.From))
                    model.FromCities.Add(f.From);
                if (!model.ToCities.Contains(f.To))
                    model.ToCities.Add(f.To);
            }

            // Apply filter - IQueryable pattern from Ch8
            IQueryable<Flight> query = context.Flights.Include(f => f.Airline);

            if (!string.IsNullOrEmpty(model.ActiveFrom))
                query = query.Where(f => f.From == model.ActiveFrom);

            if (!string.IsNullOrEmpty(model.ActiveTo))
                query = query.Where(f => f.To == model.ActiveTo);

            if (!string.IsNullOrEmpty(model.ActiveDate))
            {
                var date = Convert.ToDateTime(model.ActiveDate).Date;
                query = query.Where(f => f.Date.Date == date);
            }

            if (!string.IsNullOrEmpty(model.ActiveCabin) && model.ActiveCabin != "all")
                query = query.Where(f => f.CabinType == model.ActiveCabin);

            if (!string.IsNullOrEmpty(model.ActiveAirline))
                query = query.Where(f => f.Airline.Name == model.ActiveAirline);

            model.Flights = query.ToList();

            return View(model);
        }

        // POST: Home/Index - save filter to session, PRG
        [HttpPost]
        public IActionResult Index(FlightViewModel model)
        {
            var session = new FlightSession(HttpContext.Session);
            session.SetActiveFrom(model.ActiveFrom    ?? string.Empty);
            session.SetActiveTo(model.ActiveTo        ?? string.Empty);
            session.SetActiveDate(model.ActiveDate    ?? string.Empty);
            session.SetActiveCabin(model.ActiveCabin  ?? string.Empty);
            session.SetActiveAirline(model.ActiveAirline ?? string.Empty);

            return RedirectToAction("Index"); // PRG
        }

        // GET: Home/Detail/5
        public IActionResult Detail(int id)
        {
            var flight = context.Flights.Include(f => f.Airline)
                                        .FirstOrDefault(f => f.FlightId == id);
            if (flight == null) return NotFound();

            var cookies  = new FlightCookies(Request.Cookies);
            string[] ids = cookies.GetSelectedIds();

            bool isSelected = false;
            foreach (var s in ids)
            {
                if (s == id.ToString()) { isSelected = true; break; }
            }

            ViewBag.IsSelected    = isSelected;
            ViewBag.SelectionCount = ids.Length;

            return View(flight);
        }

        // POST: Home/Select/5 - add to cookie, PRG
        [HttpPost]
        public IActionResult Select(int id)
        {
            var getCookies = new FlightCookies(Request.Cookies);
            var setCookies = new FlightCookies(Response.Cookies);
            string[] existing = getCookies.GetSelectedIds();

            bool alreadySelected = false;
            foreach (var s in existing)
            {
                if (s == id.ToString()) { alreadySelected = true; break; }
            }

            if (!alreadySelected)
            {
                var newIds = new List<string>(existing) { id.ToString() };
                setCookies.SetSelectedIds(newIds);

                var flight = context.Flights.Find(id);
                TempData["message"] = $"Flight {flight.FlightCode} has been selected!";
            }

            return RedirectToAction("Index"); // PRG
        }

        // GET: Home/Selections
        public IActionResult Selections()
        {
            var cookies  = new FlightCookies(Request.Cookies);
            string[] ids = cookies.GetSelectedIds();

            var allFlights = context.Flights.Include(f => f.Airline).ToList();
            var flights    = new List<Flight>();
            foreach (var flight in allFlights)
            {
                foreach (var s in ids)
                {
                    if (s == flight.FlightId.ToString())
                        flights.Add(flight);
                }
            }

            ViewBag.SelectionCount = ids.Length;
            return View(flights);
        }

        // POST: Home/CancelSelection/5 - remove one, PRG
        [HttpPost]
        public IActionResult CancelSelection(int id)
        {
            var getCookies = new FlightCookies(Request.Cookies);
            var setCookies = new FlightCookies(Response.Cookies);
            string[] existing = getCookies.GetSelectedIds();

            var newIds = new List<string>();
            foreach (var s in existing)
            {
                if (s != id.ToString()) newIds.Add(s);
            }
            setCookies.SetSelectedIds(newIds);

            var flight = context.Flights.Find(id);
            TempData["message"] = $"Flight {flight.FlightCode} removed from selections.";
            return RedirectToAction("Selections"); // PRG
        }

        // POST: Home/ClearSelections - remove all, PRG
        [HttpPost]
        public IActionResult ClearSelections()
        {
            var setCookies = new FlightCookies(Response.Cookies);
            setCookies.RemoveSelectedIds();
            TempData["message"] = "All selections have been cleared.";
            return RedirectToAction("Selections"); // PRG
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
