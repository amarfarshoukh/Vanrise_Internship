using System;
using System.Linq;
using System.Web.Mvc;
using vanrise_internship.Helpers;
using vanrise_internship.Models;
using vanrise_internship.Models.ViewModels;

namespace vanrise_internship.Controllers
{
    [AuthorizeSession]
    public class PhoneNumbersController : Controller
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext();

        public ActionResult Index(string numberFilter, string deviceFilter)
        {
            var q = _context.PhoneNumbers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(numberFilter))
                q = q.Where(p => p.Number.Contains(numberFilter));

            if (!string.IsNullOrWhiteSpace(deviceFilter))
                q = q.Where(p => p.Device == deviceFilter);

            var model = q.Select(p => new PhoneNumberViewModel
            {
                ID = p.ID,
                Number = p.Number,
                Device = p.Device
            }).ToList();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(PhoneNumber phone)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    TempData["Error"] = "Please fill all required fields.";
                    return RedirectToAction("Index");
                }

                // Only insert columns that exist in DB
                var entity = new PhoneNumber { Number = phone.Number, Device = phone.Device };
                _context.PhoneNumbers.Add(entity);
                _context.SaveChanges();

                TempData["Success"] = "Phone added successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error adding phone: " + ex.Message;
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(PhoneNumberViewModel model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.Number) || string.IsNullOrWhiteSpace(model.Device))
                {
                    TempData["Error"] = "Please provide a number and select a device.";
                    return RedirectToAction("Index");
                }

                var entity = _context.PhoneNumbers.Find(model.ID);
                if (entity == null)
                {
                    TempData["Error"] = "Phone not found.";
                    return RedirectToAction("Index");
                }

                entity.Number = model.Number;
                entity.Device = model.Device;

                _context.SaveChanges();
                TempData["Success"] = "Phone updated successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error updating phone: " + ex.Message;
            }

            return RedirectToAction("Index");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            try
            {
                var phone = _context.PhoneNumbers.Find(id);
                if (phone == null)
                {
                    TempData["Error"] = "Phone number not found.";
                    return RedirectToAction("Index");
                }

                // Remove any reservations first to satisfy FK constraint
                var reservations = _context.PhoneReservations
                    .Where(r => r.PhoneNumberID == id)
                    .ToList();

                if (reservations.Any())
                {
                    _context.PhoneReservations.RemoveRange(reservations);
                }

                _context.PhoneNumbers.Remove(phone);
                _context.SaveChanges();

                TempData["Success"] = "Phone number deleted successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error deleting phone number: " + ex.GetBaseException().Message;
            }

            return RedirectToAction("Index");
        }
    }
    }
