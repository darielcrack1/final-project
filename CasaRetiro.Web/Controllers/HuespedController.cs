using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using CasaRetiro.Domain;

namespace CasaRetiro.Web.Controllers
{
    public class HuespedController : Controller
    {
        private readonly HttpClient _http;

        public HuespedController(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("Api");
        }

        public async Task<IActionResult> Index()
        {
            var lista = await _http.GetFromJsonAsync<List<Huesped>>("api/Huesped");
            return View(lista);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Huesped h)
        {
            if (ModelState.IsValid)
            {
                await _http.PostAsJsonAsync("api/Huesped", h);
                return RedirectToAction("Index");
            }

            return View(h);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var data = await _http.GetFromJsonAsync<Huesped>($"api/Huesped/{id}");
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Huesped h)
        {
            await _http.PutAsJsonAsync($"api/Huesped/{h.Id}", h);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var data = await _http.GetFromJsonAsync<Huesped>($"api/Huesped/{id}");
            return View(data);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _http.DeleteAsync($"api/Huesped/{id}");
            return RedirectToAction("Index");
        }
    }
}