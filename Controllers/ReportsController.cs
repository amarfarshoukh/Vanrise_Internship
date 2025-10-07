using System;
using System.Linq;
using System.Web.Mvc;
using vanrise_internship.Helpers;
using vanrise_internship.Models;
using vanrise_internship.Models.ViewModels;

namespace vanrise_internship.Controllers
{
    [AuthorizeSession]
    public class ReportsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // ------------------------------------------------------
        // Client type REPORT
        // ------------------------------------------------------
        public ActionResult ClientTypeReport(CEEnum? typeFilter)
        {
            using (var db = new ApplicationDbContext())
            {
                var query = db.Clients.AsQueryable();

                // ✅ Apply filter if selected
                if (typeFilter.HasValue)
                {
                    query = query.Where(c => c.Type == typeFilter.Value);
                }

                // ✅ Prepare the grouped data
                var data = query
                    .GroupBy(c => c.Type)
                    .Select(g => new ClientTypeReportViewModel
                    {
                        ClientType = g.Key.ToString(),
                        NumberOfClients = g.Count()
                    })
                    .ToList();

                // ✅ Pass the selected filter to the View
                ViewBag.TypeFilter = typeFilter;

                return View(data);
            }
        }



        // ------------------------------------------------------
        // 2️⃣ PHONE NUMBERS REPORT
        // ------------------------------------------------------
        public ActionResult PhoneNumbersReport(string deviceFilter, string statusFilter)
        {
            try
            {
                // ✅ Device dropdown
                var devices = db.PhoneNumbers.Select(p => p.Device).Distinct().ToList();
                ViewBag.Devices = new SelectList(devices);

                // ✅ Validation: invalid device filter
                if (!string.IsNullOrEmpty(deviceFilter) && !devices.Contains(deviceFilter))
                {
                    ViewBag.ErrorMessage = $"Device '{deviceFilter}' not found.";
                    return View("Error");
                }

                // ✅ Core query with status detection
                var report = (from pn in db.PhoneNumbers
                              join pr in db.PhoneReservations on pn.ID equals pr.PhoneNumberID into res
                              let status = res.Any(r => r.BED <= DateTime.Now && (r.EED == null || r.EED >= DateTime.Now))
                                            ? "Reserved" : "Unreserved"
                              where string.IsNullOrEmpty(deviceFilter) || pn.Device == deviceFilter
                              select new PhoneNumbersReportViewModel
                              {
                                  Device = pn.Device,
                                  Status = status,
                                  NumberOfPhones = 1
                              }).ToList();

                // ✅ Group by Device and Status
                var grouped = report
                    .GroupBy(x => new { x.Device, x.Status })
                    .Select(g => new PhoneNumbersReportViewModel
                    {
                        Device = g.Key.Device,
                        Status = g.Key.Status,
                        NumberOfPhones = g.Sum(x => x.NumberOfPhones)
                    })
                    .ToList();

                // ✅ Apply status filter if needed
                if (!string.IsNullOrEmpty(statusFilter))
                    grouped = grouped.Where(r => r.Status == statusFilter).ToList();

                // ✅ Handle empty report case
                if (!grouped.Any())
                    ViewBag.InfoMessage = "No phone numbers match your selected filters.";
                else
                    ViewBag.SuccessMessage = "Phone Numbers Report generated successfully.";

                return View(grouped);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "An error occurred while generating the Phone Numbers Report: " + ex.Message;
                return View("Error");
            }
        }
    }
}

