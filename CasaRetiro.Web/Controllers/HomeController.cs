using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using CasaRetiro.Domain;
using System.Linq;

namespace CasaRetiro.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly HttpClient _http;

        public HomeController(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("Api");
        }

        public async Task<IActionResult> Index()
        {
            var huespedes = await _http.GetFromJsonAsync<List<Huesped>>("api/Huesped");
            var habitaciones = await _http.GetFromJsonAsync<List<Habitacion>>("api/Habitacion");
            var reservas = await _http.GetFromJsonAsync<List<Reserva>>("api/Reserva");

            ViewBag.TotalHuespedes = huespedes?.Count ?? 0;
            ViewBag.TotalHabitaciones = habitaciones?.Count ?? 0;
            ViewBag.TotalReservas = reservas?.Count ?? 0;

            ViewBag.UltimosHuespedes = huespedes?
                .OrderByDescending(x => x.Id)
                .Take(5)
                .ToList();

            return View();
        }
    }
}