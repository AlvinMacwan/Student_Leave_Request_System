using Microsoft.AspNetCore.Mvc;
using StudentLeaveRequest.Data;
using StudentLeaveRequest.Models;
using System.Linq;

namespace StudentLeaveRequest.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var student = _context.Students
                    .FirstOrDefault(s => s.Email == model.Email && s.Password == model.Password);

                if (student != null)
                {
                    // Save student info in session (optional)
                    HttpContext.Session.SetString("StudentName", student.Name);
                    HttpContext.Session.SetInt32("StudentId", student.StudentId);


                    return RedirectToAction("Dashboard", "Student");
                }

                ViewBag.ErrorMessage = "Invalid Email or Password.";
            }
            return View(model);
        }
            [HttpGet]
        public IActionResult Register(){
            return View();
        }

            [HttpPost]
        public IActionResult Register(Student model){
            if (ModelState.IsValid)
            {
                _context.Students.Add(model);
                _context.SaveChanges();
                TempData["Success"] = "Registration successful! Please login.";
                return RedirectToAction("Login");
            }
            return View(model);
        }


        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }

    }
}
