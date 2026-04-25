using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using CasaRetiro.Domain;

namespace CasaRetiro.Web.Controllers
{
    public class HabitacionController : Controller
    {
        private readonly HttpClient _http;

        public HabitacionController(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("Api");
        }

        public async Task<IActionResult> Index()
        {
            var lista = await _http.GetFromJsonAsync<List<Habitacion>>(
                "api/Habitacion");

            return View(lista);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Habitacion h)
        {
            await _http.PostAsJsonAsync(
                "api/Habitacion", h);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            var habitacion = await _http.GetFromJsonAsync<Habitacion>(
                $"api/Habitacion/{id}");

            return View(habitacion);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Habitacion h)
        {
            await _http.PutAsJsonAsync(
                $"api/Habitacion/{h.Id}", h);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _http.DeleteAsync(
                $"api/Habitacion/{id}");

            return RedirectToAction("Index");
        }
    }
}