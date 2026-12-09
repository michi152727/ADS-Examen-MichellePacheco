namespace Salon_Backend.Datos.Models;

public class Servicio
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int DuracionMinutos { get; set; }
    public decimal Precio { get; set; }
    public bool Activo { get; set; }
    public int CategoriaServicioId { get; set; }

    public CategoriaServicio CategoriaServicio { get; set; } = null!;
    public ICollection<DetalleCita> DetallesCita { get; set; } = new List<DetalleCita>();
}
