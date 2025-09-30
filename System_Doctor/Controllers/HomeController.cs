using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System_Doctor.Datebase;
using System_Doctor.FilterdoctorVM;
using System_Doctor.Migrations;
using System_Doctor.Models;
using System_Doctor.ViewModel;

namespace System_Doctor.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private ApplicationDBcontext _db = new ApplicationDBcontext();
        private object filterdoctor;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public ViewResult BookAppointment(Filterdoctor filterdoctor)
        {
            var doctors = _db.Doctors.AsQueryable();
            if (filterdoctor.name is not null)
            {
                doctors = doctors.Where(d => d.Name.Contains(filterdoctor.name));
                 
            }
            if (filterdoctor.specialization is not null)
            {
                doctors = doctors.Where(d => d.Specialization.Contains(filterdoctor.specialization));
            }

            return View(doctors.ToList());
            
        }
        public IActionResult Doctorbook(int id)
        {
            var drbook = _db.Doctors.FirstOrDefault(d => d.Id == id);
           
            if (drbook == null)
            {
                return NotFound();
            }
            return View(drbook);

        }
        
        public IActionResult ReservationsManagement(int doctorid,System_Doctor.Models.Patient pat)
        {
            
            _db.Patients.Add(pat);
            _db.SaveChanges();

            return NoContent();
        }
        public IActionResult Viewreservations()
        {
           var patients = _db.Patients.Include(e=>e.Doctor).AsQueryable();
            return View(patients.ToList());
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
