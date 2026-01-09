using Microsoft.AspNetCore.Mvc;
using CabinetStomatologic.Web.Models;
using System.Net.Http.Json;

namespace CabinetStomatologic.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly HttpClient _httpClient;

        public AccountController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient();
            _httpClient.BaseAddress = new Uri("http://localhost:7014/");
        }

        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var response = await _httpClient.PostAsJsonAsync("api/Users/login", model);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Email sau parola incorecta";
                return View(model);
            }

            var user = await response.Content.ReadFromJsonAsync<LoginResponseModel>();

            HttpContext.Session.SetString("Email", user.email);
            HttpContext.Session.SetString("Rol", user.rol);

            return RedirectToAction("Index", "Home");
        }

    }
}
