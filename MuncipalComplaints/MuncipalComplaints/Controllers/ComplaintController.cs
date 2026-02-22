using Microsoft.AspNetCore.Mvc;
using MuncipalComplaints.Data;
using MuncipalComplaints.Models;
using Microsoft.AspNetCore.Http;
using System.IO;
using System;
using System.Linq;

namespace MuncipalComplaints.Controllers
{
    public class ComplaintController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IWebHostEnvironment _env;

        public ComplaintController(ApplicationDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        // Dashboard: list complaints for logged-in user
        public IActionResult Index()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var complaints = _db.Complaints
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.CreatedOn)
                .ToList();

            return View(complaints);
        }

        // GET: Complaint form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Create complaint
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Complaint model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid) return View(model);

            // Handle image upload
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                string fileName = Guid.NewGuid() + Path.GetExtension(model.ImageFile.FileName);
                string filePath = Path.Combine(uploadsFolder, fileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    model.ImageFile.CopyTo(fileStream);
                }

                model.ImagePath = "/uploads/" + fileName;
            }

            model.UserId = userId.Value;
            model.Status = "Pending";
            model.CreatedOn = DateTime.Now;

            _db.Complaints.Add(model);
            _db.SaveChanges();

            TempData["Success"] = "Complaint filed successfully!";
            return RedirectToAction("Index");
        }
    }
}
