namespace Salon_Backend.Datos.Models;

public enum EstadoCita
{
    Pendiente,
    Confirmada,
    EnProceso,
    Completada,
    Cancelada
}

public class Cita
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int EstilistaId { get; set; }
    public DateTime Fecha { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }
    public EstadoCita Estado { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Isv { get; set; }
    public decimal Total { get; set; }
    public string? Observaciones { get; set; }

    public Cliente Cliente { get; set; } = null!;
    public Estilista Estilista { get; set; } = null!;
    public ICollection<DetalleCita> Detalles { get; set; } = new List<DetalleCita>();
    public Pago? Pago { get; set; }
}
