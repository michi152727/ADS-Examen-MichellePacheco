namespace Salon_Backend.Datos.Models;

public class Cliente
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public DateTime FechaNacimiento { get; set; }
    public string? Notas { get; set; }

    public ICollection<Cita> Citas { get; set; } = new List<Cita>();
}
