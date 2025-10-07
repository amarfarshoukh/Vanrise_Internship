using System.Linq;
using System.Web.Mvc;
using vanrise_internship.Helpers;
using vanrise_internship.Models;
using vanrise_internship.Models.ViewModels;

namespace vanrise_internship.Controllers
{
    [AuthorizeSession]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext();

       

public ActionResult Index()
    {
        // Clients
        var clients = _context.Clients
            .Select(c => new ClientViewModel
            {
                ID = c.ID,
                Name = c.Name,
                Type = c.Type,
                BirthDate = c.BirthDate
            }).ToList();

        // Phone Numbers
        var phoneNumbers = _context.PhoneNumbers
            .Select(p => new PhoneNumberViewModel
            {
                ID = p.ID,
                Number = p.Number,
                Device = p.Device
            }).ToList();

        // Active Reservations
        var reservations = _context.PhoneReservations
            .Where(r => r.EED == null) // only active
            .Select(r => new PhoneReservationViewModel
            {
                ID = r.ID,
                ClientID = r.ClientID,
                ClientName = r.Client.Name,
                PhoneNumberID = r.PhoneNumberID,
                PhoneNumber = r.PhoneNumber.Number,
                BED = r.BED,
                EED = r.EED
            }).ToList();

        // Pass all as a Tuple or a DashboardViewModel
        ViewBag.Clients = clients;
        ViewBag.PhoneNumbers = phoneNumbers;
        ViewBag.Reservations = reservations;

        return View();
    }

        public ContentResult CheckDb()
        {
            using (var db = new vanrise_internship.Models.ApplicationDbContext())
            {
                var conn = db.Database.Connection.ConnectionString;
                var dbName = db.Database.Connection.Database;
                return Content("Connected to: " + dbName + "\n\nConnection string:\n" + conn);
            }
        }

    }
}
