using System.Linq;
using System.Web.Mvc;
using vanrise_internship.Models;
using vanrise_internship.Models.ViewModels;

namespace vanrise_internship.Controllers
{
    public class PhoneNumbersController : Controller
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext();

        // GET: PhoneNumbers
        public ActionResult Index(string numberFilter, string deviceFilter)
        {
            var phones = _context.PhoneNumbers.AsQueryable();

            if (!string.IsNullOrEmpty(numberFilter))
                phones = phones.Where(p => p.Number.Contains(numberFilter));

            if (!string.IsNullOrEmpty(deviceFilter))
                phones = phones.Where(p => p.Device == deviceFilter);

            var model = phones.Select(p => new PhoneNumberViewModel
            {
                ID = p.ID,
                Number = p.Number,
                Device = p.Device
            }).ToList();

            return View(model);
        }
    }
}

