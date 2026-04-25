using Microsoft.AspNetCore.Mvc;
using CasaRetiro.Infrastructure.Data;
using CasaRetiro.Domain;
using System.Linq;

namespace CasaRetiro.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HuespedController : ControllerBase
    {
        private readonly AppDbContext _context;

        public HuespedController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Huesped
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_context.Huespedes.ToList());
        }

        // GET: api/Huesped/1
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var huesped = _context.Huespedes.Find(id);

            if (huesped == null)
                return NotFound();

            return Ok(huesped);
        }

        // POST: api/Huesped
        [HttpPost]
        public IActionResult Post(Huesped h)
        {
            _context.Huespedes.Add(h);
            _context.SaveChanges();

            return CreatedAtAction(nameof(Get), new { id = h.Id }, h);
        }

        // PUT: api/Huesped/1
        [HttpPut("{id}")]
        public IActionResult Put(int id, Huesped h)
        {
            if (id != h.Id)
                return BadRequest();

            var existe = _context.Huespedes.Any(x => x.Id == id);

            if (!existe)
                return NotFound();

            _context.Huespedes.Update(h);
            _context.SaveChanges();

            return NoContent();
        }

        // DELETE: api/Huesped/1
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var huesped = _context.Huespedes.Find(id);

            if (huesped == null)
                return NotFound();

            _context.Huespedes.Remove(huesped);
            _context.SaveChanges();

            return NoContent();
        }
    }
}