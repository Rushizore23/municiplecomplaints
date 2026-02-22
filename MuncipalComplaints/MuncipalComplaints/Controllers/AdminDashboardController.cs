using Microsoft.AspNetCore.Mvc;
using MuncipalComplaints.Data;
using MuncipalComplaints.Models;
using System.Linq;

namespace MuncipalComplaints.Controllers
{
    public class AdminDashboardController : Controller
    {
        private readonly ApplicationDbContext _db;

        public AdminDashboardController(ApplicationDbContext db)
        {
            _db = db;
        }

        // Admin Dashboard Home
        public IActionResult Index()
        {
            return View();
        }

        // View all complaints
        public IActionResult AllComplaints()
        {
            var complaints = _db.Complaints.OrderByDescending(c => c.CreatedOn).ToList();
            return View(complaints);
        }

        // Change status of complaint
        [HttpPost]
        public IActionResult ChangeStatus(int id, string status)
        {
            var complaint = _db.Complaints.Find(id);
            if (complaint != null)
            {
                complaint.Status = status;
                _db.SaveChanges();
            }
            return RedirectToAction("AllComplaints");
        }

        // View all users
        public IActionResult Users()
        {
            var users = _db.Users.OrderBy(u => u.Id).ToList();
            return View(users);
        }

        // Delete a user
        [HttpPost]
        public IActionResult DeleteUser(int id)
        {
            var user = _db.Users.Find(id);
            if (user != null)
            {
                _db.Users.Remove(user);
                _db.SaveChanges();
            }
            return RedirectToAction("Users");
        }

        // Reports page
        public IActionResult Reports()
        {
            // Total complaints
            var totalComplaints = _db.Complaints.Count();

            // Complaints by category
            var complaintsByCategory = _db.Complaints
                .GroupBy(c => c.Category)
                .Select(g => new { Category = g.Key, Count = g.Count() })
                .ToList();

            // Complaints by status
            var complaintsByStatus = _db.Complaints
                .GroupBy(c => c.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToList();

            // Recent complaints
            var recentComplaints = _db.Complaints
                .OrderByDescending(c => c.CreatedOn)
                .Take(5)
                .ToList();

            ViewBag.TotalComplaints = totalComplaints;
            ViewBag.ComplaintsByCategory = complaintsByCategory;
            ViewBag.ComplaintsByStatus = complaintsByStatus;
            ViewBag.RecentComplaints = recentComplaints;

            return View();
        }
    }
}
