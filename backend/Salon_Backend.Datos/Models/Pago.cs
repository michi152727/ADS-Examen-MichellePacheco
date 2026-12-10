namespace Salon_Backend.Datos.Models;

public enum MetodoPago
{
    Efectivo,
    Transferencia,
    Tarjeta
}

public class Pago
{
    public int Id { get; set; }
    public int CitaId { get; set; }
    public MetodoPago Metodo { get; set; }
    public decimal Monto { get; set; }
    public DateTime Fecha { get; set; }
    public bool EsAnticipo { get; set; }

    public Cita Cita { get; set; } = null!;
}
