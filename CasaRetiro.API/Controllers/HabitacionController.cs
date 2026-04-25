using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CasaRetiro.Infrastructure.Data;
using CasaRetiro.Domain;

namespace CasaRetiro.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HabitacionController : ControllerBase
    {
        private readonly AppDbContext _context;

        public HabitacionController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var habitaciones = await _context.Habitaciones.ToListAsync();
            return Ok(habitaciones);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var habitacion = await _context.Habitaciones.FindAsync(id);

            if (habitacion == null)
                return NotFound();

            return Ok(habitacion);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Habitacion h)
        {
            _context.Habitaciones.Add(h);
            await _context.SaveChangesAsync();

            return Ok(h);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Habitacion h)
        {
            if (id != h.Id)
                return BadRequest();

            _context.Entry(h).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var habitacion = await _context.Habitaciones.FindAsync(id);

            if (habitacion == null)
                return NotFound();

            _context.Habitaciones.Remove(habitacion);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}