using System.Web.Mvc;

namespace vanrise_internship.Helpers
{
    public class AuthorizeSessionAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var session = filterContext.HttpContext.Session;
            var username = session?["Username"];

            if (username == null)
            {
                // Redirect to login if not authorized
                filterContext.Result = new RedirectResult("/Account/Login");
            }
        }
    }
}
