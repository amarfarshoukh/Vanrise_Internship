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

        // Device Management Report
        // 1️⃣ Device Management Report
        public ActionResult DeviceManagementReport(string deviceFilter)
        {
            // Device dropdown from PhoneNumbers table
            var devices = db.PhoneNumbers.Select(p => p.Device).Distinct().ToList();
            ViewBag.Devices = new SelectList(devices);

            // Join PhoneReservations -> PhoneNumbers -> Clients
            var query = from pr in db.PhoneReservations
                        join pn in db.PhoneNumbers on pr.PhoneNumberID equals pn.ID
                        join c in db.Clients on pr.ClientID equals c.ID
                        select new { pn.Device, c.Type, c.ID };

            // Filter by device if provided
            if (!string.IsNullOrEmpty(deviceFilter))
                query = query.Where(x => x.Device == deviceFilter);

            // Group by Device and Client Type
            var report = query
                .GroupBy(x => new { x.Device, x.Type })
                .Select(g => new DeviceManagementReportViewModel
                {
                    Device = g.Key.Device,
                    ClientType = g.Key.Type.ToString(),
                    NumberOfClients = g.Select(x => x.ID).Distinct().Count()
                })
                .ToList();

            return View(report);
        }
        // Phone Numbers Report
        public ActionResult PhoneNumbersReport(string deviceFilter, string statusFilter)
        {
            var devices = db.PhoneNumbers.Select(p => p.Device).Distinct().ToList();
            ViewBag.Devices = new SelectList(devices);

            var report = (from pn in db.PhoneNumbers
                          join pr in db.PhoneReservations on pn.ID equals pr.PhoneNumberID into res
                          let status = res.Any(r => r.BED <= DateTime.Now && (r.EED == null || r.EED >= DateTime.Now))
                                        ? "Reserved" : "Unreserved"
                          where string.IsNullOrEmpty(deviceFilter) || pn.Device == deviceFilter
                          select new PhoneNumbersReportViewModel
                          {
                              Device = pn.Device,
                              Status = status,
                              NumberOfPhones = 1 // will sum after grouping
                          }).ToList();

            var grouped = report
                .GroupBy(x => new { x.Device, x.Status })
                .Select(g => new PhoneNumbersReportViewModel
                {
                    Device = g.Key.Device,
                    Status = g.Key.Status,
                    NumberOfPhones = g.Sum(x => x.NumberOfPhones)
                })
                .ToList();

            if (!string.IsNullOrEmpty(statusFilter))
                grouped = grouped.Where(r => r.Status == statusFilter).ToList();

            return View(grouped);
        }
    }
}
