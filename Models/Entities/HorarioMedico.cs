namespace MediReserve.Web.Models.Entities
{
    public class HorarioMedico
    {
        public int Id { get; set; }
        public int MedicoId { get; set; }
        public int DiaSemana { get; set; } // 1=Lunes, 2=Martes, ... 7=Domingo
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public int DuracionTurnoMinutos { get; set; } = 30;

        // Navigation property
        public virtual Medico? Medico { get; set; }

        public string DiaSemanaNombre => DiaSemana switch
        {
            1 => "Lunes",
            2 => "Martes",
            3 => "Miércoles",
            4 => "Jueves",
            5 => "Viernes",
            6 => "Sábado",
            7 => "Domingo",
            _ => "Desconocido"
        };
    }
}