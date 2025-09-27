using System.Linq;
using System.Web.Mvc;
using vanrise_internship.Models;
using vanrise_internship.Models.ViewModels;

namespace vanrise_internship.Controllers
{
    public class PhoneReservationsController : Controller
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext();

        // GET: PhoneReservations
        public ActionResult Index(int? clientFilter, int? phoneNumberFilter)
        {
            var reservations = _context.PhoneReservations.AsQueryable();

            if (clientFilter.HasValue)
                reservations = reservations.Where(r => r.ClientID == clientFilter.Value);

            if (phoneNumberFilter.HasValue)
                reservations = reservations.Where(r => r.PhoneNumberID == phoneNumberFilter.Value);

            var model = reservations.Select(r => new PhoneReservationViewModel
            {
                ID = r.ID,
                ClientID = r.ClientID,
                ClientName = r.Client.Name, // <- works now
                PhoneNumberID = r.PhoneNumberID,
                PhoneNumber = r.PhoneNumber.Number, // <- works now
                BED = r.BED,
                EED = r.EED
            }).ToList();


            return View(model);
        }
    }
}
