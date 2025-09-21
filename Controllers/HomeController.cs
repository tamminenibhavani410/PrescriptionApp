using Microsoft.AspNetCore.Mvc;
using PrescriptionApp.Models;

namespace PrescriptionApp.Controllers
{
    public class HomeController : Controller
    {
        private PrescriptionDbContext context { get; set; }

        public HomeController(PrescriptionDbContext ctx) => context = ctx;

        public IActionResult Index()
        {
            var prescriptions = context.Prescription.OrderBy(m => m.MedicationName).ToList();
            return View(prescriptions);
        }
    }
}
