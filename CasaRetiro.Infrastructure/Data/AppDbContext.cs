using Microsoft.EntityFrameworkCore;
using CasaRetiro.Domain;

namespace CasaRetiro.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Huesped> Huespedes { get; set; }
        public DbSet<Habitacion> Habitaciones { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<Actividad> Actividades { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
    }
}