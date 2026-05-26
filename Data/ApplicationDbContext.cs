using MediReserve.Web.Models; // lo crearemos después
using MediReserve.Web.Models.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MediReserve.Web.Data
{
    // Cambiamos DbContext por IdentityDbContext<ApplicationUser>
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Tus DbSet originales
        public DbSet<Especialidad> Especialidades { get; set; }
        public DbSet<Medico> Medicos { get; set; }
        public DbSet<Paciente> Pacientes { get; set; }
        public DbSet<HorarioMedico> HorariosMedicos { get; set; }
        public DbSet<Reserva> Reservas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // IMPORTANTE: llamar al base

            // Tus configuraciones existentes
            modelBuilder.Entity<Reserva>()
                .HasIndex(r => new { r.MedicoId, r.FechaTurno, r.HoraTurno })
                .IsUnique();

            modelBuilder.Entity<Paciente>()
                .HasIndex(p => p.DNI)
                .IsUnique();

            modelBuilder.Entity<Medico>()
                .HasIndex(m => m.NumeroColegiado)
                .IsUnique();

            modelBuilder.Entity<Paciente>()
                .Property(p => p.FechaRegistro)
                .HasDefaultValueSql("GETDATE()");

            modelBuilder.Entity<Reserva>()
                .Property(r => r.FechaReserva)
                .HasDefaultValueSql("GETDATE()");
        }
    }
}