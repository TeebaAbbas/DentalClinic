using DentalClinic.Models;
using Microsoft.AspNetCore.Mvc;

namespace DentalClinic.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _db;

        public AccountController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var patient = _db.Patients.FirstOrDefault(p => p.Email == email);

            if (patient == null || !BCrypt.Net.BCrypt.Verify(password, patient.Password))
            {
                ViewBag.Error = "Invalid email or password";
                return View();
            }

            HttpContext.Session.SetInt32("PatientId", patient.Id);
            HttpContext.Session.SetString("PatientName", patient.FullName);
            HttpContext.Session.SetString("Role", patient.Role);

            if (patient.Role == "Doctor")
            {
                return RedirectToAction("Index", "Doctor");
            }

            return RedirectToAction("Index", "Appointment");
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Patient patient)
        {
            var exists = _db.Patients.Any(p => p.Email == patient.Email);
            if (exists)
            {
                ViewBag.Error = "This email is already registered";
                return View();
            }

            patient.Password = BCrypt.Net.BCrypt.HashPassword(patient.Password);
            patient.Role = "Patient";
            _db.Patients.Add(patient);
            _db.SaveChanges();

            return RedirectToAction("Login");
        }

        public IActionResult RegisterDoctor()
        {
            return View();
        }

        [HttpPost]
        public IActionResult RegisterDoctor(Patient patient)
        {
            var exists = _db.Patients.Any(p => p.Email == patient.Email);
            if (exists)
            {
                ViewBag.Error = "This email is already registered";
                return View();
            }

            patient.Password = BCrypt.Net.BCrypt.HashPassword(patient.Password);
            patient.Role = "Doctor";
            _db.Patients.Add(patient);
            _db.SaveChanges();

            return RedirectToAction("Login");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        public IActionResult Profile()
        {
            var patientId = HttpContext.Session.GetInt32("PatientId");
            if (patientId == null) return RedirectToAction("Login");

            var patient = _db.Patients.Find(patientId);
            return View(patient);
        }

        public IActionResult ChangePassword()
        {
            var patientId = HttpContext.Session.GetInt32("PatientId");
            if (patientId == null) return RedirectToAction("Login");
            return View();
        }

        [HttpPost]
        public IActionResult ChangePassword(string oldPassword, string newPassword)
        {
            var patientId = HttpContext.Session.GetInt32("PatientId");
            if (patientId == null) return RedirectToAction("Login");

            var patient = _db.Patients.Find(patientId);

            if (!BCrypt.Net.BCrypt.Verify(oldPassword, patient!.Password))
            {
                ViewBag.Error = "Old password is incorrect";
                return View();
            }

            patient.Password = BCrypt.Net.BCrypt.HashPassword(newPassword);
            _db.SaveChanges();

            ViewBag.Success = "Password changed successfully";
            return View();
        }
    }
}