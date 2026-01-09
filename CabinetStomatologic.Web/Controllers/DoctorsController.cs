using Microsoft.AspNetCore.Mvc;
using CabinetStomatologic.Web.Models;
using CabinetStomatologic.Web.Filters;
using System.Net.Http.Json;

namespace CabinetStomatologic.Web.Controllers
{
    [AuthorizeRole("Admin")]
    public class DoctorsController : Controller
    {
        private readonly HttpClient _httpClient;

        public DoctorsController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient();
            _httpClient.BaseAddress = new Uri("http://localhost:7014/");
        }

        // LISTA
        public async Task<IActionResult> Index()
        {
            var doctors = await _httpClient.GetFromJsonAsync<List<Doctor>>("api/Doctors");
            return View(doctors);
        }

        // CREATE
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Doctor doctor)
        {
            if (!ModelState.IsValid)
                return View(doctor);

            await _httpClient.PostAsJsonAsync("api/Doctors", doctor);
            return RedirectToAction(nameof(Index));
        }

        // EDIT
        public async Task<IActionResult> Edit(int id)
        {
            var doctor = await _httpClient.GetFromJsonAsync<Doctor>($"api/Doctors/{id}");
            return View(doctor);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Doctor doctor)
        {
            if (!ModelState.IsValid)
                return View(doctor);

            await _httpClient.PutAsJsonAsync($"api/Doctors/{id}", doctor);
            return RedirectToAction(nameof(Index));
        }

        // DELETE
        public async Task<IActionResult> Delete(int id)
        {
            var doctor = await _httpClient.GetFromJsonAsync<Doctor>($"api/Doctors/{id}");
            return View(doctor);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _httpClient.DeleteAsync($"api/Doctors/{id}");
            return RedirectToAction(nameof(Index));
        }
    }
}
