using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using CasaRetiro.Domain;

namespace CasaRetiro.Web.Controllers
{
    public class ActividadController : Controller
    {
        private readonly HttpClient _http;

        public ActividadController(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("Api");
        }

        
        public async Task<IActionResult> Index()
        {
            var lista = await _http.GetFromJsonAsync<List<Actividad>>("api/Actividad");
            return View(lista);
        }

        
        public IActionResult Create()
        {
            return View();
        }

        
        [HttpPost]
        public async Task<IActionResult> Create(Actividad a)
        {
            if (!ModelState.IsValid)
                return View(a);

            var response = await _http.PostAsJsonAsync("api/Actividad", a);

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            var error = await response.Content.ReadAsStringAsync();
            return Content("ERROR: " + error);
        }

        
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _http.DeleteAsync($"api/Actividad/{id}");

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            var error = await response.Content.ReadAsStringAsync();
            return Content("ERROR: " + error);
        }
    }
}