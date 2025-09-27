using System;
using System.Linq;
using System.Web.Mvc;
using vanrise_internship.Models;
using vanrise_internship.Models.ViewModels;

namespace vanrise_internship.Controllers
{
    public class ClientsController : Controller
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext();

        // GET: Clients
        public ActionResult Index(string nameFilter, CEEnum? typeFilter)
        {
            var clients = _context.Clients.AsQueryable();

            if (!string.IsNullOrEmpty(nameFilter))
                clients = clients.Where(c => c.Name.Contains(nameFilter));

            if (typeFilter.HasValue)
                clients = clients.Where(c => c.Type == typeFilter.Value);

            var model = clients.Select(c => new ClientViewModel
            {
                ID = c.ID,
                Name = c.Name,
                Type = c.Type,
                BirthDate = c.BirthDate
            }).ToList();

            return View(model);
        }

        // -----------------------------
        // CREATE CLIENT
        // -----------------------------
        public ActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Client client)
        {
            if (ModelState.IsValid)
            {
                _context.Clients.Add(client);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(client);
        }

        // -----------------------------
        // EDIT CLIENT
        // -----------------------------
        public ActionResult Edit(int id)
        {
            var client = _context.Clients.Find(id);
            if (client == null) return HttpNotFound();
            return View(client);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Client client)
        {
            if (ModelState.IsValid)
            {
                var dbClient = _context.Clients.Find(client.ID);
                if (dbClient == null) return HttpNotFound();

                dbClient.Name = client.Name;
                dbClient.Type = client.Type;
                dbClient.BirthDate = client.Type == CEEnum.Individual ? client.BirthDate : null;

                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(client);
        }

        // -----------------------------
        // RESERVE PHONE NUMBER
        // -----------------------------
        // GET: Reserve
        public ActionResult Reserve(int id)
        {
            var client = _context.Clients.Find(id);
            if (client == null) return HttpNotFound();

            // Use Select projection to avoid EF trying to map ClientID in PhoneReservation
            var phoneNumbers = _context.PhoneNumbers
                .Select(p => new
                {
                    p.ID,
                    p.Number
                })
                .ToList();

            ViewBag.PhoneNumbers = new SelectList(phoneNumbers, "ID", "Number");
            ViewBag.ClientId = id;

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Reserve(PhoneReservation reservation)
        {
            if (ModelState.IsValid)
            {
                reservation.BED = DateTime.Now;
                reservation.EED = null;

                _context.PhoneReservations.Add(reservation);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.PhoneNumbers = _context.PhoneNumbers.ToList();
            return View(reservation);
        }

        // -----------------------------
        // UNRESERVE PHONE NUMBER
        // -----------------------------
        // GET: Display reservations
        // GET: Unreserve
        public ActionResult Unreserve(int clientId)
        {
            var client = _context.Clients.Find(clientId);
            if (client == null) return HttpNotFound();

            // Get all active reservations for this client
            var activeReservations = _context.PhoneReservations
                .Where(r => r.ClientID == clientId && r.EED == null)
                .Select(r => new
                {
                    r.PhoneNumberID,
                    r.PhoneNumber.Number
                })
                .ToList();

            ViewBag.Reservations = new SelectList(activeReservations, "PhoneNumberID", "Number");
            ViewBag.ClientId = clientId;

            return View();
        }


        // POST: end reservation
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Unreserve(int clientId, int phoneNumberId)
        {
            var reservation = _context.PhoneReservations
                .FirstOrDefault(r => r.ClientID == clientId && r.PhoneNumberID == phoneNumberId && r.EED == null);

            if (reservation != null)
            {
                reservation.EED = DateTime.Now;
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
