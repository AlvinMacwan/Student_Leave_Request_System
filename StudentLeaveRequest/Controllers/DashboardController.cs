using Microsoft.AspNetCore.Mvc;

namespace StudentLeaveRequest.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            // Check if student is logged in
            if (HttpContext.Session.GetInt32("StudentId") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.StudentName = HttpContext.Session.GetString("StudentName");
            return View();
        }
    }
}
