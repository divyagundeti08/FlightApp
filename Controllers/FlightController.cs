using Microsoft.AspNetCore.Mvc;
using FlightApp.Models;
using FlightApp.Data;
using System.Linq;

namespace FlightApp.Controllers
{
    public class FlightController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FlightController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LIST PAGE
        public IActionResult Index()
        {
            var flights = _context.Flights.ToList();
            return View(flights);
        }

        // ADD OR EDIT (GET)
        public IActionResult AddEdit(string? id)
{
    if (string.IsNullOrEmpty(id))
        return View(new Flight());

    // Extract FlightNumber from slug
    string flightNumber = id.Split('-')[0].ToUpper();

    var flight = _context.Flights
        .FirstOrDefault(f => f.FlightNumber.ToUpper() == flightNumber);

    if (flight == null)
        return NotFound();

    return View(flight);
}

        // ADD OR EDIT (POST)
        [HttpPost]
[ValidateAntiForgeryToken]
public IActionResult AddEdit(Flight flight)
{
    if (!ModelState.IsValid)
        return View(flight);

    // Force FlightNumber to lowercase before saving
    flight.FlightNumber = flight.FlightNumber.ToLower();

    var existingFlight = _context.Flights
        .FirstOrDefault(f => f.FlightNumber == flight.FlightNumber);

    if (existingFlight == null)
    {
        _context.Flights.Add(flight);
    }
    else
    {
        existingFlight.From = flight.From;
        existingFlight.To = flight.To;
        existingFlight.Date = flight.Date;
        existingFlight.Price = flight.Price;
    }

    _context.SaveChanges();
    return RedirectToAction("Index");
}



        // GET
public IActionResult Delete(string id)
{
    if (string.IsNullOrEmpty(id))
        return RedirectToAction("Index");

    // Extract FlightNumber from slug
    string flightNumber = id.Split('-')[0].ToUpper();

    var flight = _context.Flights
        .FirstOrDefault(f => f.FlightNumber.ToUpper() == flightNumber);

    if (flight == null)
        return NotFound();

    return View(flight);
}

// POST
[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult DeleteConfirmed(string FlightNumber)
{
    var flight = _context.Flights
        .FirstOrDefault(f => f.FlightNumber == FlightNumber.ToLower());

    if (flight == null)
        return NotFound();

    _context.Flights.Remove(flight);
    _context.SaveChanges();

    return RedirectToAction("Index");
}

    }
}
