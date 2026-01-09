using Microsoft.AspNetCore.Mvc;
using CabinetStomatologic.Web.Models;
using CabinetStomatologic.Web.Filters;
using System.Net.Http.Json;

namespace CabinetStomatologic.Web.Controllers
{
    [AuthorizeRole("Admin")]
    public class PatientsController : Controller
    {
        private readonly HttpClient _httpClient;

        public PatientsController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient();
            _httpClient.BaseAddress = new Uri("http://localhost:7014/");
        }

        // GET: Patients
        public async Task<IActionResult> Index()
        {
            var patients = await _httpClient.GetFromJsonAsync<List<Patient>>("api/Patients");
            return View(patients);
        }

        // GET: Patients/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Patients/Create
        [HttpPost]
        public async Task<IActionResult> Create(Patient patient)
        {
            if (!ModelState.IsValid)
            {
                return View(patient);
            }

            await _httpClient.PostAsJsonAsync("api/Patients", patient);

            return RedirectToAction(nameof(Index));
        }

        // GET: Patients/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var patient = await _httpClient.GetFromJsonAsync<Patient>($"api/Patients/{id}");
            return View(patient);
        }

        // POST: Patients/Edit/5
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Patient patient)
        {
            if (!ModelState.IsValid)
            {
                return View(patient);
            }

            await _httpClient.PutAsJsonAsync($"api/Patients/{id}", patient);

            return RedirectToAction(nameof(Index));
        }

        // GET: Patients/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var patient = await _httpClient.GetFromJsonAsync<Patient>($"api/Patients/{id}");
            return View(patient);
        }

        // POST: Patients/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _httpClient.DeleteAsync($"api/Patients/{id}");
            return RedirectToAction(nameof(Index));
        }



    }
}
