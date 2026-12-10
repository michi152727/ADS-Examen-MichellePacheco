using System.ComponentModel.DataAnnotations;
using Salon_Backend.Datos.Models;

namespace Salon_Backend.Logica.Dtos;

public class CategoriaServicioDto
{
    public int Id { get; set; }
    [Required, StringLength(100)] public string Nombre { get; set; } = string.Empty;
}

public class CategoriaServicioGuardarDto
{
    [Required, StringLength(100)] public string Nombre { get; set; } = string.Empty;
}

public class ServicioDto
{
    public int Id { get; set; }
    [Required, StringLength(150)] public string Nombre { get; set; } = string.Empty;
    [StringLength(500)] public string? Descripcion { get; set; }
    [Range(1, 1440)] public int DuracionMinutos { get; set; }
    [Range(typeof(decimal), "0.01", "99999999.99")] public decimal Precio { get; set; }
    public bool Activo { get; set; }
    public int CategoriaServicioId { get; set; }
    public string? CategoriaServicio { get; set; }
}

public class ServicioGuardarDto
{
    [Required, StringLength(150)] public string Nombre { get; set; } = string.Empty;
    [StringLength(500)] public string? Descripcion { get; set; }
    [Range(1, 1440)] public int DuracionMinutos { get; set; }
    [Range(typeof(decimal), "0.01", "99999999.99")] public decimal Precio { get; set; }
    public bool Activo { get; set; } = true;
    [Range(1, int.MaxValue)] public int CategoriaServicioId { get; set; }
}

public class ClienteDto
{
    public int Id { get; set; }
    [Required, StringLength(150)] public string Nombre { get; set; } = string.Empty;
    [Required, StringLength(25)] public string Telefono { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(150)] public string Correo { get; set; } = string.Empty;
    [Required] public DateTime FechaNacimiento { get; set; }
    [StringLength(500)] public string? Notas { get; set; }
}

public class ClienteGuardarDto
{
    [Required, StringLength(150)] public string Nombre { get; set; } = string.Empty;
    [Required, StringLength(25)] public string Telefono { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(150)] public string Correo { get; set; } = string.Empty;
    [Required] public DateTime FechaNacimiento { get; set; }
    [StringLength(500)] public string? Notas { get; set; }
}

public class EstilistaDto
{
    public int Id { get; set; }
    [Required, StringLength(150)] public string Nombre { get; set; } = string.Empty;
    [Required, StringLength(150)] public string Especialidad { get; set; } = string.Empty;
    [Required, StringLength(25)] public string Telefono { get; set; } = string.Empty;
    public bool Activo { get; set; }
    [Range(typeof(decimal), "0", "100")] public decimal PorcentajeComision { get; set; }
}

public class EstilistaGuardarDto
{
    [Required, StringLength(150)] public string Nombre { get; set; } = string.Empty;
    [Required, StringLength(150)] public string Especialidad { get; set; } = string.Empty;
    [Required, StringLength(25)] public string Telefono { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
    [Range(typeof(decimal), "0", "100")] public decimal PorcentajeComision { get; set; }
}

public class HorarioDto
{
    public int Id { get; set; }
    public int EstilistaId { get; set; }
    [Required, StringLength(20)] public string DiaSemana { get; set; } = string.Empty;
    [Required] public TimeSpan HoraInicio { get; set; }
    [Required] public TimeSpan HoraFin { get; set; }
}

public class HorarioGuardarDto
{
    [Range(1, int.MaxValue)] public int EstilistaId { get; set; }
    [Required, StringLength(20)] public string DiaSemana { get; set; } = string.Empty;
    [Required] public TimeSpan HoraInicio { get; set; }
    [Required] public TimeSpan HoraFin { get; set; }
}

public class DetalleCitaDto
{
    public int Id { get; set; }
    public int ServicioId { get; set; }
    public string? Servicio { get; set; }
    [Range(1, 100)] public int Cantidad { get; set; }
    [Range(typeof(decimal), "0.01", "99999999.99")] public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
}

public class DetalleCitaGuardarDto
{
    [Range(1, int.MaxValue)] public int ServicioId { get; set; }
    [Range(1, 100)] public int Cantidad { get; set; }
}

public class CitaDto
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public string? Cliente { get; set; }
    public int EstilistaId { get; set; }
    public string? Estilista { get; set; }
    public DateTime Fecha { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }
    public string Estado { get; set; } = string.Empty;
    public decimal Subtotal { get; set; }
    public decimal Isv { get; set; }
    public decimal Total { get; set; }
    public string? Observaciones { get; set; }
    public List<DetalleCitaDto> Detalles { get; set; } = [];
    public PagoDto? Pago { get; set; }
}

public class CitaGuardarDto
{
    [Range(1, int.MaxValue)] public int ClienteId { get; set; }
    [Range(1, int.MaxValue)] public int EstilistaId { get; set; }
    [Required] public DateTime Fecha { get; set; }
    [Required] public TimeSpan HoraInicio { get; set; }
    [Required, StringLength(20)] public string Estado { get; set; } = nameof(EstadoCita.Pendiente);
    [StringLength(500)] public string? Observaciones { get; set; }
    [Required, MinLength(1)] public List<DetalleCitaGuardarDto> Detalles { get; set; } = [];
}

public class PagoDto
{
    public int Id { get; set; }
    public int CitaId { get; set; }
    public string Metodo { get; set; } = string.Empty;
    public decimal Monto { get; set; }
    public DateTime Fecha { get; set; }
    public bool EsAnticipo { get; set; }
}

public class PagoGuardarDto
{
    [Range(1, int.MaxValue)] public int CitaId { get; set; }
    [Required, StringLength(20)] public string Metodo { get; set; } = string.Empty;
    [Range(typeof(decimal), "0.01", "99999999.99")] public decimal Monto { get; set; }
    [Required] public DateTime Fecha { get; set; }
    public bool EsAnticipo { get; set; }
}

public class ReporteCitasDiaDto
{
    public DateTime Fecha { get; set; }
    public int CantidadCitas { get; set; }
    public decimal Ingresos { get; set; }
    public Dictionary<string, decimal> DesglosePorMetodoPago { get; set; } = [];
    public List<CitaDto> Citas { get; set; } = [];
}
