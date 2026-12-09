namespace Salon_Backend.Datos.Models;

public class Estilista
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Especialidad { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public bool Activo { get; set; }
    public decimal PorcentajeComision { get; set; }

    public ICollection<Cita> Citas { get; set; } = new List<Cita>();
    public ICollection<Horario> Horarios { get; set; } = new List<Horario>();
}
