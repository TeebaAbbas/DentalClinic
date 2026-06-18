using DentalClinic.Models;
using Microsoft.AspNetCore.Mvc;

namespace DentalClinic.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly AppDbContext _db;

        public AppointmentController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var patientId = HttpContext.Session.GetInt32("PatientId");
            if (patientId == null) return RedirectToAction("Login", "Account");

            var appointments = _db.Appointments
                .Where(a => a.PatientId == patientId)
                .OrderByDescending(a => a.AppointmentDate)
                .ToList();

            return View(appointments);
        }

        public IActionResult Create()
        {
            var patientId = HttpContext.Session.GetInt32("PatientId");
            if (patientId == null) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Appointment appointment)
        {
            var patientId = HttpContext.Session.GetInt32("PatientId");
            if (patientId == null) return RedirectToAction("Login", "Account");

            appointment.PatientId = patientId.Value;
            appointment.Status = "Pending";
            _db.Appointments.Add(appointment);
            _db.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Cancel(int id)
        {
            var patientId = HttpContext.Session.GetInt32("PatientId");
            if (patientId == null) return RedirectToAction("Login", "Account");

            var appointment = _db.Appointments.Find(id);
            if (appointment == null || appointment.PatientId != patientId)
                return RedirectToAction("Index");

            appointment.Status = "Cancelled";
            _db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}