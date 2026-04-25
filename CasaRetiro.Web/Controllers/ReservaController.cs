using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using CasaRetiro.Domain;

namespace CasaRetiro.Web.Controllers
{
    public class ReservaController : Controller
    {
        private readonly HttpClient _http;

        public ReservaController(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("Api");
        }

        public async Task<IActionResult> Index()
        {
            var lista = await _http.GetFromJsonAsync<List<Reserva>>("api/Reserva");
            return View(lista);
        }

        
        public async Task<IActionResult> Create()
        {
            await CargarDatos();
            return View();
        }

        
        [HttpPost]
        public async Task<IActionResult> Create(Reserva r)
        {
            if (!ModelState.IsValid)
            {
                await CargarDatos();
                return View(r);
            }

            var response = await _http.PostAsJsonAsync("api/Reserva", r);

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            var error = await response.Content.ReadAsStringAsync();

            await CargarDatos();
            ViewBag.Error = error;

            return View(r);
        }

        
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _http.DeleteAsync($"api/Reserva/{id}");

            if (response.IsSuccessStatusCode)
                return RedirectToAction("Index");

            var error = await response.Content.ReadAsStringAsync();
            return Content("ERROR: " + error);
        }

     
        private async Task CargarDatos()
        {
            ViewBag.Huespedes = await _http.GetFromJsonAsync<List<Huesped>>("api/Huesped");
            ViewBag.Habitaciones = await _http.GetFromJsonAsync<List<Habitacion>>("api/Habitacion");
        }
    }
}