using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CasaRetiro.Infrastructure.Data;
using CasaRetiro.Domain;

namespace CasaRetiro.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservaController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReservaController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var reservas = await _context.Reservas
                .Include(r => r.Huesped)
                .Include(r => r.Habitacion)
                .ToListAsync();

            return Ok(reservas);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Reserva r)
        {
            try
            {
                _context.Reservas.Add(r);
                await _context.SaveChangesAsync();

                return Ok(r);
            }
            catch (Exception ex)
            {
                return BadRequest(
                    ex.InnerException?.Message ?? ex.Message
                );
            }
        }

        // 🔥 NUEVO MÉTODO DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var reserva = await _context.Reservas.FindAsync(id);

            if (reserva == null)
                return NotFound("Reserva no encontrada");

            _context.Reservas.Remove(reserva);
            await _context.SaveChangesAsync();

            return Ok("Reserva eliminada");
        }
    }
}