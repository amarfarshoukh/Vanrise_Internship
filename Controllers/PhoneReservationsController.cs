using System;
using System.Linq;
using System.Web.Mvc;
using vanrise_internship.Helpers;
using vanrise_internship.Models;
using vanrise_internship.Models.ViewModels;

namespace vanrise_internship.Controllers
{
    [AuthorizeSession]
    public class PhoneReservationsController : Controller
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext();

        // ======================================================
        // GET: PhoneReservations
        // ======================================================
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
                ClientName = r.Client.Name,
                PhoneNumberID = r.PhoneNumberID,
                PhoneNumber = r.PhoneNumber.Number,
                BED = r.BED,
                EED = r.EED
            }).ToList();

            return View(model);
        }

        // ======================================================
        // POST: Reserve Phone Number
        // ======================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Reserve(int clientId, int phoneNumberId, DateTime bed)
        {
            try
            {
                var reservation = new PhoneReservation
                {
                    ClientID = clientId,
                    PhoneNumberID = phoneNumberId,
                    BED = bed,
                    EED = null
                };

                _context.PhoneReservations.Add(reservation);
                _context.SaveChanges(); // ✅ Save to DB

                // ✅ Redirect to report to refresh counts
                return RedirectToAction("PhoneNumbersReport", "Reports");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error reserving phone number: " + ex.Message;
                return View("Error");
            }
        }

        // ======================================================
        // POST: Unreserve Phone Number
        // ======================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Unreserve(int id)
        {
            try
            {
                var reservation = _context.PhoneReservations.Find(id);

                if (reservation != null)
                {
                    reservation.EED = DateTime.Now;
                    _context.SaveChanges(); // ✅ Save update
                }

                // ✅ Redirect to report to refresh counts
                return RedirectToAction("PhoneNumbersReport", "Reports");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Error unreserving phone number: " + ex.Message;
                return View("Error");
            }
        }

        // ======================================================
        // CLEANUP
        // ======================================================
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _context.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}

