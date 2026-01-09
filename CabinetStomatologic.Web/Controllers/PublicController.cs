using Microsoft.AspNetCore.Mvc;
using CabinetStomatologic.Web.Models;
using System.Net.Http.Json;

namespace CabinetStomatologic.Web.Controllers
{
    public class PublicController : Controller
    {
        private readonly HttpClient _httpClient;

        public PublicController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7014/");
        }

        // CREARE CONT PACIENT
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(Patient patient)
        {
            await _httpClient.PostAsJsonAsync("api/Patients", patient);
            return RedirectToAction("CreateAppointment");
        }

        // PROGRAMARE ONLINE
        public async Task<IActionResult> CreateAppointment()
        {
            ViewBag.Doctors = await _httpClient.GetFromJsonAsync<List<Doctor>>("api/Doctors");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAppointment(Appointment appointment)
        {
            appointment.Status = "Solicitata";
            await _httpClient.PostAsJsonAsync("api/Appointments", appointment);
            return RedirectToAction("Success");
        }

        public IActionResult StartAppointment()
        {
            var patientId = HttpContext.Session.GetInt32("PatientId");

            if (patientId == null)
            {
                return RedirectToAction("Register");
            }

            return RedirectToAction("CreateAppointment");
        }

        public IActionResult Success()
        {
            return View();
        }
    }
}
