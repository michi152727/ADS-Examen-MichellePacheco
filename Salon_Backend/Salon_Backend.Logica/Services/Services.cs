using Microsoft.EntityFrameworkCore;
using Salon_Backend.Datos;
using Salon_Backend.Datos.Models;
using Salon_Backend.Logica.Constants;
using Salon_Backend.Logica.Domain;
using Salon_Backend.Logica.Dtos;
using Salon_Backend.Logica.Exceptions;

namespace Salon_Backend.Logica.Services;

public interface ICategoriaServicioService
{
    Task<IReadOnlyList<CategoriaServicioDto>> ObtenerTodosAsync(CancellationToken ct = default);
    Task<CategoriaServicioDto> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<CategoriaServicioDto> CrearAsync(CategoriaServicioGuardarDto dto, CancellationToken ct = default);
    Task ActualizarAsync(int id, CategoriaServicioGuardarDto dto, CancellationToken ct = default);
    Task EliminarAsync(int id, CancellationToken ct = default);
}
public interface IClienteService
{
    Task<IReadOnlyList<ClienteDto>> ObtenerTodosAsync(string? busqueda = null, CancellationToken ct = default);
    Task<ClienteDto> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<ClienteDto> CrearAsync(ClienteGuardarDto dto, CancellationToken ct = default);
    Task ActualizarAsync(int id, ClienteGuardarDto dto, CancellationToken ct = default);
    Task EliminarAsync(int id, CancellationToken ct = default);
}
public interface IServicioService
{
    Task<IReadOnlyList<ServicioDto>> ObtenerTodosAsync(CancellationToken ct = default);
    Task<ServicioDto> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<ServicioDto> CrearAsync(ServicioGuardarDto dto, CancellationToken ct = default);
    Task ActualizarAsync(int id, ServicioGuardarDto dto, CancellationToken ct = default);
    Task EliminarAsync(int id, CancellationToken ct = default);
}
public interface IEstilistaService
{
    Task<IReadOnlyList<EstilistaDto>> ObtenerTodosAsync(CancellationToken ct = default);
    Task<EstilistaDto> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<EstilistaDto> CrearAsync(EstilistaGuardarDto dto, CancellationToken ct = default);
    Task ActualizarAsync(int id, EstilistaGuardarDto dto, CancellationToken ct = default);
    Task EliminarAsync(int id, CancellationToken ct = default);
}
public interface IHorarioService
{
    Task<IReadOnlyList<HorarioDto>> ObtenerTodosAsync(CancellationToken ct = default);
    Task<HorarioDto> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<HorarioDto> CrearAsync(HorarioGuardarDto dto, CancellationToken ct = default);
    Task ActualizarAsync(int id, HorarioGuardarDto dto, CancellationToken ct = default);
    Task EliminarAsync(int id, CancellationToken ct = default);
}
public interface ICitaService
{
    Task<IReadOnlyList<CitaDto>> ObtenerTodosAsync(DateTime? fecha, int? estilistaId, string? estado, int? clienteId, CancellationToken ct = default);
    Task<CitaDto> ObtenerPorIdAsync(int id, CancellationToken ct = default);
    Task<CitaDto> CrearAsync(CitaGuardarDto dto, CancellationToken ct = default);
    Task ActualizarAsync(int id, CitaGuardarDto dto, CancellationToken ct = default);
    Task EliminarAsync(int id, CancellationToken ct = default);
    Task<ReporteCitasDiaDto> ObtenerReporteDelDiaAsync(DateTime fecha, CancellationToken ct = default);
}
public interface IPagoService
{
    Task<PagoDto> RegistrarAsync(PagoGuardarDto dto, CancellationToken ct = default);
    Task<PagoDto> ObtenerPorIdAsync(int id, CancellationToken ct = default);
}

public sealed class CategoriaServicioService(AppDbContext db) : ICategoriaServicioService
{
    public async Task<IReadOnlyList<CategoriaServicioDto>> ObtenerTodosAsync(CancellationToken ct = default) =>
        await db.CategoriasServicio.AsNoTracking().OrderBy(x => x.Nombre).Select(x => new CategoriaServicioDto { Id = x.Id, Nombre = x.Nombre }).ToListAsync(ct);

    public async Task<CategoriaServicioDto> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
        await db.CategoriasServicio.AsNoTracking().Where(x => x.Id == id).Select(x => new CategoriaServicioDto { Id = x.Id, Nombre = x.Nombre }).FirstOrDefaultAsync(ct)
        ?? throw new NotFoundException(Mensajes.CategoriaNoEncontrada);

    public async Task<CategoriaServicioDto> CrearAsync(CategoriaServicioGuardarDto dto, CancellationToken ct = default)
    {
        var entity = new CategoriaServicio { Nombre = dto.Nombre.Trim() };
        db.CategoriasServicio.Add(entity);
        await db.SaveChangesAsync(ct);
        return new CategoriaServicioDto { Id = entity.Id, Nombre = entity.Nombre };
    }

    public async Task ActualizarAsync(int id, CategoriaServicioGuardarDto dto, CancellationToken ct = default)
    {
        var entity = await db.CategoriasServicio.FindAsync([id], ct) ?? throw new NotFoundException(Mensajes.CategoriaNoEncontrada);
        entity.Nombre = dto.Nombre.Trim();
        await db.SaveChangesAsync(ct);
    }

    public async Task EliminarAsync(int id, CancellationToken ct = default)
    {
        var entity = await db.CategoriasServicio.FindAsync([id], ct) ?? throw new NotFoundException(Mensajes.CategoriaNoEncontrada);
        db.CategoriasServicio.Remove(entity);
        await db.SaveChangesAsync(ct);
    }
}

public sealed class ClienteService(AppDbContext db) : IClienteService
{
    public async Task<IReadOnlyList<ClienteDto>> ObtenerTodosAsync(string? busqueda = null, CancellationToken ct = default)
    {
        var query = db.Clientes.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(busqueda)) query = query.Where(x => x.Nombre.Contains(busqueda) || x.Telefono.Contains(busqueda));
        return await query.OrderBy(x => x.Nombre).Select(MapCliente).ToListAsync(ct);
    }
    public async Task<ClienteDto> ObtenerPorIdAsync(int id, CancellationToken ct = default) =>
        await db.Clientes.AsNoTracking().Where(x => x.Id == id).Select(MapCliente).FirstOrDefaultAsync(ct) ?? throw new NotFoundException(Mensajes.ClienteNoEncontrado);
    public async Task<ClienteDto> CrearAsync(ClienteGuardarDto dto, CancellationToken ct = default)
    {
        var entity = new Cliente { Nombre = dto.Nombre.Trim(), Telefono = dto.Telefono.Trim(), Correo = dto.Correo.Trim(), FechaNacimiento = dto.FechaNacimiento, Notas = dto.Notas?.Trim() };
        db.Clientes.Add(entity); await db.SaveChangesAsync(ct); return ToDto(entity);
    }
    public async Task ActualizarAsync(int id, ClienteGuardarDto dto, CancellationToken ct = default)
    {
        var entity = await db.Clientes.FindAsync([id], ct) ?? throw new NotFoundException(Mensajes.ClienteNoEncontrado);
        entity.Nombre = dto.Nombre.Trim(); entity.Telefono = dto.Telefono.Trim(); entity.Correo = dto.Correo.Trim(); entity.FechaNacimiento = dto.FechaNacimiento; entity.Notas = dto.Notas?.Trim();
        await db.SaveChangesAsync(ct);
    }
    public async Task EliminarAsync(int id, CancellationToken ct = default)
    {
        var entity = await db.Clientes.FindAsync([id], ct) ?? throw new NotFoundException(Mensajes.ClienteNoEncontrado); db.Clientes.Remove(entity); await db.SaveChangesAsync(ct);
    }
    private static readonly System.Linq.Expressions.Expression<Func<Cliente, ClienteDto>> MapCliente = x => new ClienteDto { Id = x.Id, Nombre = x.Nombre, Telefono = x.Telefono, Correo = x.Correo, FechaNacimiento = x.FechaNacimiento, Notas = x.Notas };
    private static ClienteDto ToDto(Cliente x) => new() { Id = x.Id, Nombre = x.Nombre, Telefono = x.Telefono, Correo = x.Correo, FechaNacimiento = x.FechaNacimiento, Notas = x.Notas };
}

public sealed class ServicioService(AppDbContext db) : IServicioService
{
    public async Task<IReadOnlyList<ServicioDto>> ObtenerTodosAsync(CancellationToken ct = default) => await db.Servicios.AsNoTracking().Include(x => x.CategoriaServicio).OrderBy(x => x.Nombre).Select(ToDtoExpression).ToListAsync(ct);
    public async Task<ServicioDto> ObtenerPorIdAsync(int id, CancellationToken ct = default) => await db.Servicios.AsNoTracking().Include(x => x.CategoriaServicio).Where(x => x.Id == id).Select(ToDtoExpression).FirstOrDefaultAsync(ct) ?? throw new NotFoundException(Mensajes.ServicioNoEncontrado);
    public async Task<ServicioDto> CrearAsync(ServicioGuardarDto dto, CancellationToken ct = default)
    {
        await ValidarCategoria(dto.CategoriaServicioId, ct); var entity = new Servicio { Nombre = dto.Nombre.Trim(), Descripcion = dto.Descripcion?.Trim(), DuracionMinutos = dto.DuracionMinutos, Precio = dto.Precio, Activo = dto.Activo, CategoriaServicioId = dto.CategoriaServicioId }; db.Servicios.Add(entity); await db.SaveChangesAsync(ct); return await ObtenerPorIdAsync(entity.Id, ct);
    }
    public async Task ActualizarAsync(int id, ServicioGuardarDto dto, CancellationToken ct = default)
    {
        var entity = await db.Servicios.FindAsync([id], ct) ?? throw new NotFoundException(Mensajes.ServicioNoEncontrado); await ValidarCategoria(dto.CategoriaServicioId, ct); entity.Nombre = dto.Nombre.Trim(); entity.Descripcion = dto.Descripcion?.Trim(); entity.DuracionMinutos = dto.DuracionMinutos; entity.Precio = dto.Precio; entity.Activo = dto.Activo; entity.CategoriaServicioId = dto.CategoriaServicioId; await db.SaveChangesAsync(ct);
    }
    public async Task EliminarAsync(int id, CancellationToken ct = default) { var entity = await db.Servicios.FindAsync([id], ct) ?? throw new NotFoundException(Mensajes.ServicioNoEncontrado); db.Servicios.Remove(entity); await db.SaveChangesAsync(ct); }
    private async Task ValidarCategoria(int id, CancellationToken ct) { if (!await db.CategoriasServicio.AnyAsync(x => x.Id == id, ct)) throw new BadRequestException(Mensajes.CategoriaNoEncontrada); }
    private static readonly System.Linq.Expressions.Expression<Func<Servicio, ServicioDto>> ToDtoExpression = x => new ServicioDto { Id = x.Id, Nombre = x.Nombre, Descripcion = x.Descripcion, DuracionMinutos = x.DuracionMinutos, Precio = x.Precio, Activo = x.Activo, CategoriaServicioId = x.CategoriaServicioId, CategoriaServicio = x.CategoriaServicio.Nombre };
}

public sealed class EstilistaService(AppDbContext db) : IEstilistaService
{
    public async Task<IReadOnlyList<EstilistaDto>> ObtenerTodosAsync(CancellationToken ct = default) => await db.Estilistas.AsNoTracking().OrderBy(x => x.Nombre).Select(ToDtoExpression).ToListAsync(ct);
    public async Task<EstilistaDto> ObtenerPorIdAsync(int id, CancellationToken ct = default) => await db.Estilistas.AsNoTracking().Where(x => x.Id == id).Select(ToDtoExpression).FirstOrDefaultAsync(ct) ?? throw new NotFoundException(Mensajes.EstilistaNoEncontrado);
    public async Task<EstilistaDto> CrearAsync(EstilistaGuardarDto dto, CancellationToken ct = default) { var e = ToEntity(dto); db.Estilistas.Add(e); await db.SaveChangesAsync(ct); return ToDto(e); }
    public async Task ActualizarAsync(int id, EstilistaGuardarDto dto, CancellationToken ct = default) { var e = await db.Estilistas.FindAsync([id], ct) ?? throw new NotFoundException(Mensajes.EstilistaNoEncontrado); e.Nombre = dto.Nombre.Trim(); e.Especialidad = dto.Especialidad.Trim(); e.Telefono = dto.Telefono.Trim(); e.Activo = dto.Activo; e.PorcentajeComision = dto.PorcentajeComision; await db.SaveChangesAsync(ct); }
    public async Task EliminarAsync(int id, CancellationToken ct = default) { var e = await db.Estilistas.FindAsync([id], ct) ?? throw new NotFoundException(Mensajes.EstilistaNoEncontrado); db.Estilistas.Remove(e); await db.SaveChangesAsync(ct); }
    private static Estilista ToEntity(EstilistaGuardarDto d) => new() { Nombre = d.Nombre.Trim(), Especialidad = d.Especialidad.Trim(), Telefono = d.Telefono.Trim(), Activo = d.Activo, PorcentajeComision = d.PorcentajeComision };
    private static EstilistaDto ToDto(Estilista x) => new() { Id = x.Id, Nombre = x.Nombre, Especialidad = x.Especialidad, Telefono = x.Telefono, Activo = x.Activo, PorcentajeComision = x.PorcentajeComision };
    private static readonly System.Linq.Expressions.Expression<Func<Estilista, EstilistaDto>> ToDtoExpression = x => new EstilistaDto { Id = x.Id, Nombre = x.Nombre, Especialidad = x.Especialidad, Telefono = x.Telefono, Activo = x.Activo, PorcentajeComision = x.PorcentajeComision };
}

public sealed class HorarioService(AppDbContext db) : IHorarioService
{
    public async Task<IReadOnlyList<HorarioDto>> ObtenerTodosAsync(CancellationToken ct = default) => await db.Horarios.AsNoTracking().OrderBy(x => x.EstilistaId).ThenBy(x => x.DiaSemana).Select(ToDtoExpression).ToListAsync(ct);
    public async Task<HorarioDto> ObtenerPorIdAsync(int id, CancellationToken ct = default) => await db.Horarios.AsNoTracking().Where(x => x.Id == id).Select(ToDtoExpression).FirstOrDefaultAsync(ct) ?? throw new NotFoundException(Mensajes.HorarioNoEncontrado);
    public async Task<HorarioDto> CrearAsync(HorarioGuardarDto dto, CancellationToken ct = default) { var e = await Preparar(dto, ct); db.Horarios.Add(e); await db.SaveChangesAsync(ct); return ToDto(e); }
    public async Task ActualizarAsync(int id, HorarioGuardarDto dto, CancellationToken ct = default) { var e = await db.Horarios.FindAsync([id], ct) ?? throw new NotFoundException(Mensajes.HorarioNoEncontrado); var nuevo = await Preparar(dto, ct); e.EstilistaId = nuevo.EstilistaId; e.DiaSemana = nuevo.DiaSemana; e.HoraInicio = nuevo.HoraInicio; e.HoraFin = nuevo.HoraFin; await db.SaveChangesAsync(ct); }
    public async Task EliminarAsync(int id, CancellationToken ct = default) { var e = await db.Horarios.FindAsync([id], ct) ?? throw new NotFoundException(Mensajes.HorarioNoEncontrado); db.Horarios.Remove(e); await db.SaveChangesAsync(ct); }
    private async Task<Horario> Preparar(HorarioGuardarDto d, CancellationToken ct) { if (!await db.Estilistas.AnyAsync(x => x.Id == d.EstilistaId, ct)) throw new BadRequestException(Mensajes.EstilistaNoEncontrado); if (d.HoraInicio >= d.HoraFin) throw new BadRequestException(Mensajes.HorarioInvalido); return new Horario { EstilistaId = d.EstilistaId, DiaSemana = ParseDia(d.DiaSemana), HoraInicio = d.HoraInicio, HoraFin = d.HoraFin }; }
    private static HorarioDto ToDto(Horario x) => new() { Id = x.Id, EstilistaId = x.EstilistaId, DiaSemana = DiaEnEspanol(x.DiaSemana), HoraInicio = x.HoraInicio, HoraFin = x.HoraFin };
    private static readonly System.Linq.Expressions.Expression<Func<Horario, HorarioDto>> ToDtoExpression = x => new HorarioDto { Id = x.Id, EstilistaId = x.EstilistaId, DiaSemana = x.DiaSemana.ToString(), HoraInicio = x.HoraInicio, HoraFin = x.HoraFin };
    internal static DayOfWeek ParseDia(string dia) => dia.Trim().ToLowerInvariant() switch { "domingo" or "sunday" => DayOfWeek.Sunday, "lunes" or "monday" => DayOfWeek.Monday, "martes" or "tuesday" => DayOfWeek.Tuesday, "miércoles" or "miercoles" or "wednesday" => DayOfWeek.Wednesday, "jueves" or "thursday" => DayOfWeek.Thursday, "viernes" or "friday" => DayOfWeek.Friday, "sábado" or "sabado" or "saturday" => DayOfWeek.Saturday, _ => throw new BadRequestException(Mensajes.DiaSemanaInvalido) };
    private static string DiaEnEspanol(DayOfWeek d) => d switch { DayOfWeek.Sunday => "Domingo", DayOfWeek.Monday => "Lunes", DayOfWeek.Tuesday => "Martes", DayOfWeek.Wednesday => "Miércoles", DayOfWeek.Thursday => "Jueves", DayOfWeek.Friday => "Viernes", _ => "Sábado" };
}

public sealed class CitaService(AppDbContext db) : ICitaService
{
    public async Task<IReadOnlyList<CitaDto>> ObtenerTodosAsync(DateTime? fecha, int? estilistaId, string? estado, int? clienteId, CancellationToken ct = default)
    {
        var query = ConsultaCitas();
        if (fecha.HasValue) query = query.Where(x => x.Fecha.Date == fecha.Value.Date);
        if (estilistaId.HasValue) query = query.Where(x => x.EstilistaId == estilistaId.Value);
        if (clienteId.HasValue) query = query.Where(x => x.ClienteId == clienteId.Value);
        if (!string.IsNullOrWhiteSpace(estado)) { CitaDomainService.ValidarEstado(estado); query = query.Where(x => x.Estado.ToString() == estado); }
        var citas = await query.OrderBy(x => x.Fecha).ThenBy(x => x.HoraInicio).ToListAsync(ct);
        return citas.Select(ToDto).ToList();
    }

    public async Task<CitaDto> ObtenerPorIdAsync(int id, CancellationToken ct = default)
    {
        var cita = await ConsultaCitas().FirstOrDefaultAsync(x => x.Id == id, ct) ?? throw new NotFoundException(Mensajes.CitaNoEncontrada);
        return ToDto(cita);
    }

    public async Task<CitaDto> CrearAsync(CitaGuardarDto dto, CancellationToken ct = default)
    {
        var entity = await Construir(dto, null, ct);
        db.Citas.Add(entity);
        await db.SaveChangesAsync(ct);
        return await ObtenerPorIdAsync(entity.Id, ct);
    }

    public async Task ActualizarAsync(int id, CitaGuardarDto dto, CancellationToken ct = default)
    {
        var entity = await db.Citas.Include(x => x.Detalles).FirstOrDefaultAsync(x => x.Id == id, ct) ?? throw new NotFoundException(Mensajes.CitaNoEncontrada);
        var nueva = await Construir(dto, id, ct);
        entity.ClienteId = nueva.ClienteId; entity.EstilistaId = nueva.EstilistaId; entity.Fecha = nueva.Fecha; entity.HoraInicio = nueva.HoraInicio; entity.HoraFin = nueva.HoraFin; entity.Estado = nueva.Estado; entity.Subtotal = nueva.Subtotal; entity.Isv = nueva.Isv; entity.Total = nueva.Total; entity.Observaciones = nueva.Observaciones;
        db.DetallesCita.RemoveRange(entity.Detalles);
        entity.Detalles = nueva.Detalles;
        await db.SaveChangesAsync(ct);
    }

    public async Task EliminarAsync(int id, CancellationToken ct = default)
    {
        var entity = await db.Citas.FindAsync([id], ct) ?? throw new NotFoundException(Mensajes.CitaNoEncontrada);
        db.Citas.Remove(entity); await db.SaveChangesAsync(ct);
    }

    public async Task<ReporteCitasDiaDto> ObtenerReporteDelDiaAsync(DateTime fecha, CancellationToken ct = default)
    {
        var citas = await ConsultaCitas().Where(x => x.Fecha.Date == fecha.Date).ToListAsync(ct);
        var pagos = citas.Where(x => x.Pago is not null).Select(x => x.Pago!).GroupBy(x => x.Metodo.ToString()).ToDictionary(x => x.Key, x => x.Sum(p => p.Monto));
        return new ReporteCitasDiaDto { Fecha = fecha.Date, CantidadCitas = citas.Count, Ingresos = pagos.Values.Sum(), DesglosePorMetodoPago = pagos, Citas = citas.Select(ToDto).ToList() };
    }

    private async Task<Cita> Construir(CitaGuardarDto dto, int? id, CancellationToken ct)
    {
        CitaDomainService.ValidarEstado(dto.Estado);
        if (!await db.Clientes.AnyAsync(x => x.Id == dto.ClienteId, ct)) throw new BadRequestException(Mensajes.ClienteNoEncontrado);
        if (!await db.Estilistas.AnyAsync(x => x.Id == dto.EstilistaId, ct)) throw new BadRequestException(Mensajes.EstilistaNoEncontrado);
        var ids = dto.Detalles.Select(x => x.ServicioId).Distinct().ToList();
        var servicios = await db.Servicios.Where(x => ids.Contains(x.Id) && x.Activo).ToListAsync(ct);
        if (servicios.Count != ids.Count) throw new BadRequestException(Mensajes.ServicioNoEncontrado);
        var entity = new Cita { Id = id ?? 0, ClienteId = dto.ClienteId, EstilistaId = dto.EstilistaId, Fecha = dto.Fecha.Date, HoraInicio = dto.HoraInicio, Estado = Enum.Parse<EstadoCita>(dto.Estado, true), Observaciones = dto.Observaciones?.Trim(), Detalles = dto.Detalles.Select(x => new DetalleCita { ServicioId = x.ServicioId, Cantidad = x.Cantidad }).ToList() };
        CitaDomainService.Calcular(entity, servicios);
        var horarios = await db.Horarios.Where(x => x.EstilistaId == entity.EstilistaId).ToListAsync(ct);
        CitaDomainService.ValidarHorarioLaboral(entity, horarios);
        var existentes = await db.Citas.Where(x => x.EstilistaId == entity.EstilistaId && x.Fecha.Date == entity.Fecha.Date).ToListAsync(ct);
        CitaDomainService.ValidarTraslape(entity, existentes);
        return entity;
    }

    private IQueryable<Cita> ConsultaCitas() => db.Citas.AsNoTracking().Include(x => x.Cliente).Include(x => x.Estilista).Include(x => x.Detalles).ThenInclude(x => x.Servicio).Include(x => x.Pago);
    private static CitaDto ToDto(Cita x) => new() { Id = x.Id, ClienteId = x.ClienteId, Cliente = x.Cliente?.Nombre, EstilistaId = x.EstilistaId, Estilista = x.Estilista?.Nombre, Fecha = x.Fecha, HoraInicio = x.HoraInicio, HoraFin = x.HoraFin, Estado = x.Estado.ToString(), Subtotal = x.Subtotal, Isv = x.Isv, Total = x.Total, Observaciones = x.Observaciones, Detalles = x.Detalles.Select(d => new DetalleCitaDto { Id = d.Id, ServicioId = d.ServicioId, Servicio = d.Servicio?.Nombre, Cantidad = d.Cantidad, PrecioUnitario = d.PrecioUnitario, Subtotal = d.Subtotal }).ToList(), Pago = x.Pago is null ? null : new PagoDto { Id = x.Pago.Id, CitaId = x.Pago.CitaId, Metodo = x.Pago.Metodo.ToString(), Monto = x.Pago.Monto, Fecha = x.Pago.Fecha, EsAnticipo = x.Pago.EsAnticipo } };
}

public sealed class PagoService(AppDbContext db) : IPagoService
{
    public async Task<PagoDto> RegistrarAsync(PagoGuardarDto dto, CancellationToken ct = default)
    {
        CitaDomainService.ValidarMetodoPago(dto.Metodo);
        if (!await db.Citas.AnyAsync(x => x.Id == dto.CitaId, ct)) throw new BadRequestException(Mensajes.CitaNoEncontrada);
        if (await db.Pagos.AnyAsync(x => x.CitaId == dto.CitaId, ct)) throw new ConflictException(Mensajes.PagoExistente);
        var entity = new Pago { CitaId = dto.CitaId, Metodo = Enum.Parse<MetodoPago>(dto.Metodo, true), Monto = dto.Monto, Fecha = dto.Fecha, EsAnticipo = dto.EsAnticipo };
        db.Pagos.Add(entity); await db.SaveChangesAsync(ct);
        return ToDto(entity);
    }
    public async Task<PagoDto> ObtenerPorIdAsync(int id, CancellationToken ct = default) { var e = await db.Pagos.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct) ?? throw new NotFoundException(Mensajes.PagoNoEncontrado); return ToDto(e); }
    private static PagoDto ToDto(Pago x) => new() { Id = x.Id, CitaId = x.CitaId, Metodo = x.Metodo.ToString(), Monto = x.Monto, Fecha = x.Fecha, EsAnticipo = x.EsAnticipo };
}
