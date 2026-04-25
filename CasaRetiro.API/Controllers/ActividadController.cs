using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CasaRetiro.Infrastructure.Data;
using CasaRetiro.Domain;

namespace CasaRetiro.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActividadController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ActividadController(AppDbContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var actividades = await _context.Actividades.ToListAsync();
            return Ok(actividades);
        }

        
        [HttpPost]
        public async Task<IActionResult> Create(Actividad a)
        {
            _context.Actividades.Add(a);
            await _context.SaveChangesAsync();

            return Ok(a);
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var actividad = await _context.Actividades.FindAsync(id);

            if (actividad == null)
                return NotFound("Actividad no encontrada");

            _context.Actividades.Remove(actividad);
            await _context.SaveChangesAsync();

            return Ok("Actividad eliminada");
        }
    }
}