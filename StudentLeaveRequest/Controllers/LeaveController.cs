using Microsoft.AspNetCore.Mvc;
using StudentLeaveRequest.Data;
using StudentLeaveRequest.Models;
using System.Linq;

namespace StudentLeaveRequest.Controllers
{
    public class LeaveController : Controller
    {
        private readonly AppDbContext _context;

        public LeaveController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Apply()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Apply(LeaveRequest request)
        {
            if (ModelState.IsValid)
            {
                _context.LeaveRequests.Add(request);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Leave request submitted successfully!";
                return RedirectToAction("Summary");
            }

            return View(request);
        }

        [HttpGet]
        public IActionResult Summary()
        {
            var leaves = _context.LeaveRequests.ToList();
            return View(leaves);
        }
    }
}
