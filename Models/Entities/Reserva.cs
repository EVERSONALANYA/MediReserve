namespace MediReserve.Web.Models.Entities
{
    public class Reserva
    {
        public string? UserId { get; set; }
        public int Id { get; set; }
        public string CodigoReserva { get; set; } = string.Empty;
        public DateTime FechaReserva { get; set; }
        public DateTime FechaTurno { get; set; }
        public TimeSpan HoraTurno { get; set; }
        public int PacienteId { get; set; }
        public int MedicoId { get; set; }
        public string? MotivoConsulta { get; set; }
        public string Estado { get; set; } = "Confirmada";
        public string? MotivoCancelacion { get; set; }
        public DateTime? FechaCancelacion { get; set; }

        // Navigation properties
        public virtual Paciente? Paciente { get; set; }
        public virtual Medico? Medico { get; set; }

        // Propiedades calculadas
        public string HoraFormateada => HoraTurno.ToString(@"hh\:mm");
        public string FechaTurnoFormateada => FechaTurno.ToString("dd/MM/yyyy");
        public bool EsCancelable => Estado == "Confirmada" && FechaTurno > DateTime.Now.AddHours(2);
    }
}