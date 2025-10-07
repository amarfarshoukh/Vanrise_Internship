using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using vanrise_internship.Helpers;
using vanrise_internship.Models;
using vanrise_internship.Models.ViewModels;

namespace vanrise_internship.Controllers
{
    [AuthorizeSession]
    public class ClientsController : Controller
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext();

        // ===========================
        // INDEX (List + Filters)
        // ===========================
        public ActionResult Index(string nameFilter, CEEnum? typeFilter)
        {
            try
            {
                // 1) Base clients query (no lazy loading here)
                var clientsQuery = _context.Clients.AsNoTracking().AsQueryable();

                if (!string.IsNullOrWhiteSpace(nameFilter))
                    clientsQuery = clientsQuery.Where(c => c.Name.Contains(nameFilter));

                if (typeFilter.HasValue)
                    clientsQuery = clientsQuery.Where(c => c.Type == typeFilter.Value);

                // 2) Materialize clients first
                var clientList = clientsQuery
                    .Select(c => new ClientViewModel
                    {
                        ID = c.ID,
                        Name = c.Name,
                        Type = c.Type,
                        BirthDate = c.BirthDate
                    })
                    .ToList();

                // 3) Materialize all phones for the Reserve modal
                var allPhones = _context.PhoneNumbers
                    .AsNoTracking()
                    .Select(p => new SelectListItem
                    {
                        Value = p.ID.ToString(),
                        Text = p.Number
                    })
                    .ToList();

                // 4) Materialize active reservations (join to phone numbers in the same SQL)
                var activeReservations = _context.PhoneReservations
                    .AsNoTracking()
                    .Where(r => r.EED == null)
                    .Select(r => new
                    {
                        r.ClientID,
                        r.PhoneNumberID,
                        Phone = r.PhoneNumber.Number
                    })
                    .ToList();

                // 5) Build viewbags in memory (no DB involved now)
                var activeCounts = activeReservations
                    .GroupBy(r => r.ClientID)
                    .ToDictionary(g => g.Key, g => g.Count());

                var activePhonesByClient = activeReservations
                    .GroupBy(r => r.ClientID)
                    .ToDictionary(
                        g => g.Key,
                        g => (IEnumerable<SelectListItem>)g
                                .Select(x => new SelectListItem
                                {
                                    Value = x.PhoneNumberID.ToString(),
                                    Text = x.Phone
                                })
                                .ToList()
                    );

                ViewBag.AllPhones = allPhones;
                ViewBag.ActiveReservationsCount = activeCounts;
                ViewBag.ActivePhonesByClient = activePhonesByClient;

                return View(clientList);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Failed to load clients: " +
                                    (ex.InnerException != null ? ex.InnerException.Message : ex.Message);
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
                if (!ModelState.IsValid)
                {
                    // find specific validation error
                    var ageError = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .FirstOrDefault(e => e.ErrorMessage.Contains("18"));

                    TempData["Error"] = ageError != null
                        ? "Client must be older than 18 years."
                        : "Please correct the validation errors.";
                    return RedirectToAction("Index");
                }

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
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error while updating client: " + ex.Message;
            }

            return RedirectToAction("Index");
        }

        // ===========================
        // RESERVE PHONE (Modal)
        // ===========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Reserve(ReserveViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    TempData["Error"] = "Please select a valid phone number.";
                    return RedirectToAction("Index");
                }

                var reservation = new PhoneReservation
                {
                    ClientID = model.ClientID,
                    PhoneNumberID = model.PhoneNumberID,
                    BED = DateTime.Now,
                    EED = null
                };

                _context.PhoneReservations.Add(reservation);
                _context.SaveChanges();

                TempData["Success"] = "Phone number reserved successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error while reserving phone: " + ex.Message;
            }

            return RedirectToAction("Index");
        }

        // ===========================
        // UNRESERVE PHONE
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
                .Select(r => new { r.PhoneNumberID, r.PhoneNumber.Number })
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
                    TempData["Error"] = "No active reservation found.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error while unreserving phone: " + ex.Message;
            }
            return RedirectToAction("PhoneNumbersReport", "Reports");

        }

        // ===========================
        // DELETE CLIENT
        // ===========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int clientId)
        {
            try
            {
                var dbClient = _context.Clients.Find(clientId);
                if (dbClient == null)
                {
                    TempData["Error"] = "Client not found.";
                    return RedirectToAction("Index");
                }

                var reservations = _context.PhoneReservations
                    .Where(r => r.ClientID == clientId)
                    .ToList();
                _context.PhoneReservations.RemoveRange(reservations);

                _context.Clients.Remove(dbClient);
                _context.SaveChanges();

                TempData["Success"] = "Client deleted successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error deleting client: " + ex.Message;
            }

            return RedirectToAction("PhoneNumbersReport", "Reports");

        }
    }
}
public class SelectListItemComparer : IEqualityComparer<SelectListItem>
{
    public bool Equals(SelectListItem x, SelectListItem y) => x?.Value == y?.Value;
    public int GetHashCode(SelectListItem obj) => (obj.Value ?? "").GetHashCode();
}