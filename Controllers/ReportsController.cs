using System;
using System.Linq;
using System.Web.Mvc;
using vanrise_internship.Models;
using vanrise_internship.Models.ViewModels;

namespace vanrise_internship.Controllers
{
    public class ReportsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // ------------------------------------------------------
        // 1️⃣ DEVICE MANAGEMENT REPORT
        // ------------------------------------------------------
        public ActionResult DeviceManagementReport(string deviceFilter)
        {
            try
            {
                // ✅ Load device list for dropdown
                var devices = db.PhoneNumbers.Select(p => p.Device).Distinct().ToList();
                ViewBag.Devices = new SelectList(devices);

                // ✅ Validation: if user entered a filter that doesn’t exist
                if (!string.IsNullOrEmpty(deviceFilter) && !devices.Contains(deviceFilter))
                {
                    ViewBag.ErrorMessage = $"Device '{deviceFilter}' not found.";
                    return View("Error");
                }

                // ✅ Main query
                var query = from pr in db.PhoneReservations
                            join pn in db.PhoneNumbers on pr.PhoneNumberID equals pn.ID
                            join c in db.Clients on pr.ClientID equals c.ID
                            select new { pn.Device, c.Type, c.ID };

                // ✅ Filter by device if provided
                if (!string.IsNullOrEmpty(deviceFilter))
                    query = query.Where(x => x.Device == deviceFilter);

                // ✅ Group and project
                var report = query
                    .GroupBy(x => new { x.Device, x.Type })
                    .Select(g => new DeviceManagementReportViewModel
                    {
                        Device = g.Key.Device,
                        ClientType = g.Key.Type.ToString(),
                        NumberOfClients = g.Select(x => x.ID).Distinct().Count()
                    })
                    .ToList();

                // ✅ Handle empty result
                if (!report.Any())
                    ViewBag.InfoMessage = "No data available for the selected filters.";

                ViewBag.SuccessMessage = "Device Management Report generated successfully.";
                return View(report);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "An error occurred while generating the Device Management Report: " + ex.Message;
                return View("Error");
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

