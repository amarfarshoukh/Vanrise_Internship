
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace vanrise_internship
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            // Optional local demo account; never commit a password.
            var demoPassword = Environment.GetEnvironmentVariable("VANRISE_DEMO_PASSWORD");
            if (string.IsNullOrWhiteSpace(demoPassword) || demoPassword.Length < 9)
                return;

            using (var db = new vanrise_internship.Models.ApplicationDbContext())
            {
                if (!db.Users.Any(u => u.Username == "admin"))
                {
                    db.Users.Add(new vanrise_internship.Models.User
                    {
                        Username = "admin",
                        PasswordHash = vanrise_internship.Helpers.PasswordHelper.HashPassword(demoPassword)
                    });
                    db.SaveChanges();
                }
            }

        }
    }
}
