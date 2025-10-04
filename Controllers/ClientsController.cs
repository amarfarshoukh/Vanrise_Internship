using System;
using System.Linq;
using System.Web.Mvc;
using vanrise_internship.Models;
using vanrise_internship.Models.ViewModels;
using System.Data.Entity;

namespace vanrise_internship.Controllers
{
    public class ClientsController : Controller
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext();

        // ===========================
        // INDEX (Filter + List)
        // ===========================
        public ActionResult Index(string nameFilter, CEEnum? typeFilter)
        {
            try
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
            catch (Exception ex)
            {
                TempData["Error"] = "Failed to load clients: " + ex.Message;
                return View(Enumerable.Empty<ClientViewModel>());
            }
        }

        // ===========================
        // CREATE CLIENT
        // ===========================
        public ActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Client client)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _context.Clients.Add(client);
                    _context.SaveChanges();
                    TempData["Success"] = "Client added successfully!";
                    return RedirectToAction("Index");
                }

                TempData["Error"] = "Failed to add client. Please check all required fields.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error while adding client: " + ex.Message;
            }

            return View(client);
        }

        // ===========================
        // EDIT CLIENT
        // ===========================
        public ActionResult Edit(int id)
        {
            var client = _context.Clients.Find(id);
            if (client == null)
            {
                TempData["Error"] = "Client not found.";
                return RedirectToAction("Index");
            }
            return View(client);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Client client)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var dbClient = _context.Clients.Find(client.ID);
                    if (dbClient == null)
                    {
                        TempData["Error"] = "Client not found.";
                        return RedirectToAction("Index");
                    }

                    dbClient.Name = client.Name;
                    dbClient.Type = client.Type;
                    dbClient.BirthDate = client.Type == CEEnum.Individual ? client.BirthDate : null;

                    _context.SaveChanges();
                    TempData["Success"] = "Client updated successfully!";
                    return RedirectToAction("Index");
                }

                TempData["Error"] = "Validation failed. Please correct all errors.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error while updating client: " + ex.Message;
            }

            return View(client);
        }

        // ===========================
        // RESERVE PHONE NUMBER
        // ===========================
        public ActionResult Reserve(int id)
        {
            var client = _context.Clients.Find(id);
            if (client == null)
            {
                TempData["Error"] = "Client not found.";
                return RedirectToAction("Index");
            }

            var phoneNumbers = _context.PhoneNumbers
                .Select(p => new { p.ID, p.Number })
                .ToList();

            ViewBag.PhoneNumbers = new SelectList(phoneNumbers, "ID", "Number");
            ViewBag.ClientId = id;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Reserve(PhoneReservation reservation)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    reservation.BED = DateTime.Now;
                    reservation.EED = null;

                    _context.PhoneReservations.Add(reservation);
                    _context.SaveChanges();

                    TempData["Success"] = "Phone number reserved successfully!";
                    return RedirectToAction("Index");
                }

                TempData["Error"] = "Failed to reserve phone. Please check all fields.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error while reserving phone: " + ex.Message;
            }

            var phoneNumbers = _context.PhoneNumbers
                .Select(p => new { p.ID, p.Number })
                .ToList();

            ViewBag.PhoneNumbers = new SelectList(phoneNumbers, "ID", "Number");
            return View(reservation);
        }

        // ===========================
        // UNRESERVE PHONE NUMBER
        // ===========================
        public ActionResult Unreserve(int clientId)
        {
            var client = _context.Clients.Find(clientId);
            if (client == null)
            {
                TempData["Error"] = "Client not found.";
                return RedirectToAction("Index");
            }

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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Unreserve(int clientId, int phoneNumberId)
        {
            try
            {
                var reservation = _context.PhoneReservations
                    .FirstOrDefault(r => r.ClientID == clientId && r.PhoneNumberID == phoneNumberId && r.EED == null);

                if (reservation != null)
                {
                    reservation.EED = DateTime.Now;
                    _context.SaveChanges();
                    TempData["Success"] = "Phone number unreserved successfully!";
                }
                else
                {
                    TempData["Error"] = "No active reservation found for this phone number.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error while unreserving phone: " + ex.Message;
            }

            return RedirectToAction("Index");
        }
    }
}

