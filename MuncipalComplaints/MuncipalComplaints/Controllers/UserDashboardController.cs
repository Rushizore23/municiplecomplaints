using Microsoft.AspNetCore.Mvc;

namespace MuncipalComplaints.Controllers
{
    public class UserDashboardController : Controller
    {
        public IActionResult Index()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            return RedirectToAction("Index", "Complaint");
        }
    }
}
