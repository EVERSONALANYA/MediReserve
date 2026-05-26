namespace MediReserve.Web.Models.Entities
{
    public class Paciente
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string DNI { get; set; } = string.Empty;
        public string? Telefono { get; set; }
        public string? Email { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public string? Direccion { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Activo { get; set; } = true;

        // Navigation property
        public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();

        public string NombreCompleto => $"{Nombre} {Apellido}";
        public int Edad => FechaNacimiento.HasValue ? DateTime.Today.Year - FechaNacimiento.Value.Year : 0;
    }
}