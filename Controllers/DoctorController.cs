using DentalClinic.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DentalClinic.Controllers
{
    public class DoctorController : Controller
    {
        private readonly AppDbContext _db;

        public DoctorController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index(string? search)
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Doctor") return RedirectToAction("Login", "Account");

            var query = _db.Appointments
                .Include(a => a.Patient)
                .OrderByDescending(a => a.AppointmentDate);

            var appointments = query.ToList();

            if (!string.IsNullOrEmpty(search))
            {
                appointments = appointments
                    .Where(a => a.Patient != null &&
                           a.Patient.FullName.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            ViewBag.Search = search;
            return View(appointments);
        }

        public IActionResult Confirm(int id)
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Doctor") return RedirectToAction("Login", "Account");

            var appointment = _db.Appointments.Find(id);
            if (appointment != null)
            {
                appointment.Status = "Confirmed";
                _db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}