using Microsoft.AspNetCore.Mvc;
using CabinetStomatologic.Web.Models;
using CabinetStomatologic.Web.Filters;
using System.Net.Http.Json;

namespace CabinetStomatologic.Web.Controllers
{
    [AuthorizeRole("Admin")]
    public class AppointmentsController : Controller
    {
        private readonly HttpClient _httpClient;

        public AppointmentsController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient();
            _httpClient.BaseAddress = new Uri("http://localhost:7014/");
        }

        // ===============================
        // LISTA PROGRAMARI (calendar)
        // ===============================
        public IActionResult Index()
        {
            // NU mai trimitem lista, calendarul o ia prin AJAX
            return View();
        }

        // ===============================
        // CALENDAR EVENTS (IMPORTANT)
        // ===============================
        [HttpGet]
        public async Task<IActionResult> GetCalendarEvents()
        {
            var appointments =
                await _httpClient.GetFromJsonAsync<List<Appointment>>("api/Appointments");

            var events = appointments.Select(a => new
            {
                id = a.AppointmentId,
                title = $"Doctor #{a.DoctorId}",
                start = a.DataProgramare.ToString("yyyy-MM-ddTHH:mm:ss"),
                color = "#0d6efd",
                 url = Url.Action("Delete", "Appointments", new { id = a.AppointmentId })
            });

            return Json(events);
        }

        // ===============================
        // CREATE
        // ===============================
        public async Task<IActionResult> Create()
        {
            var patients = await _httpClient.GetFromJsonAsync<List<Patient>>("api/Patients");
            var doctors = await _httpClient.GetFromJsonAsync<List<Doctor>>("api/Doctors");

            ViewBag.Patients = patients;
            ViewBag.Doctors = doctors;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Appointment appointment)
        {
            if (!ModelState.IsValid)
            {
                var patients = await _httpClient.GetFromJsonAsync<List<Patient>>("api/Patients");
                var doctors = await _httpClient.GetFromJsonAsync<List<Doctor>>("api/Doctors");

                ViewBag.Patients = patients;
                ViewBag.Doctors = doctors;

                return View(appointment);
            }

            // 👇 SETARE STATUS IMPLICIT
            appointment.Status = "Programat";

            await _httpClient.PostAsJsonAsync("api/Appointments", appointment);
            return RedirectToAction(nameof(Index));
        }


        // ===============================
        // DELETE
        // ===============================
        public async Task<IActionResult> Delete(int id)
        {
            var appointment =
                await _httpClient.GetFromJsonAsync<Appointment>($"api/Appointments/{id}");

            return View(appointment);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _httpClient.DeleteAsync($"api/Appointments/{id}");
            return RedirectToAction(nameof(Index));
        }

    }
}
