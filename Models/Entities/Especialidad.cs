namespace MediReserve.Web.Models.Entities
{
    public class Especialidad
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }

        // Navigation property
        public virtual ICollection<Medico> Medicos { get; set; } = new List<Medico>();
    }
}
