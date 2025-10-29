using Microsoft.AspNetCore.Mvc;

namespace StudentLeaveRequest.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Dashboard()
        {
            var name = HttpContext.Session.GetString("StudentName") ?? "Student";
            ViewBag.StudentName = name;
            return View();
        }
    }
}
