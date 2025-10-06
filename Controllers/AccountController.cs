using System.Linq;
using System.Web.Mvc;
using vanrise_internship.Models;
using vanrise_internship.Models.ViewModels;
using vanrise_internship.Helpers; // Assuming PasswordHelper is here

namespace vanrise_internship.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        // GET: /Account/Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model)
        {
            // 1️⃣ Check empty fields
            if (string.IsNullOrWhiteSpace(model.Username) || string.IsNullOrWhiteSpace(model.Password))
            {
                ModelState.AddModelError("", "Please enter both username and password.");
                return View(model);
            }

            // 2️⃣ Check password length
            if (model.Password.Length < 9)
            {
                ModelState.AddModelError("Password", "Password must be at least 9 characters long.");
                return View(model);
            }

            // 3️⃣ Hash password and verify user
            var hashed = PasswordHelper.HashPassword(model.Password);
            var user = db.Users.FirstOrDefault(u => u.Username == model.Username && u.PasswordHash == hashed);

            // 4️⃣ Invalid credentials → show message under password field
            if (user == null)
            {
                ViewBag.LoginError = "Username or password is wrong.";
                return View(model);
            }

            // 5️⃣ Success → save session and redirect
            Session["UserId"] = user.Id;
            Session["Username"] = user.Username;

            return RedirectToAction("Index", "Clients");
        }

        // Logout action
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

    }
}



