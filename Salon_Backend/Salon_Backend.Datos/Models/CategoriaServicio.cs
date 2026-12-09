namespace Salon_Backend.Datos.Models;

public class CategoriaServicio
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;

    public ICollection<Servicio> Servicios { get; set; } = new List<Servicio>();
}
