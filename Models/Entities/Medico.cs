namespace MediReserve.Web.Models.Entities
{
    public class Medico
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public int EspecialidadId { get; set; }
        public string? Telefono { get; set; }
        public string? Email { get; set; }
        public string NumeroColegiado { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;

        // Navigation properties
        public virtual Especialidad? Especialidad { get; set; }
        public virtual ICollection<HorarioMedico> HorariosAtencion { get; set; } = new List<HorarioMedico>();
        public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();

        public string NombreCompleto => $"{Nombre} {Apellido}";
    }
}