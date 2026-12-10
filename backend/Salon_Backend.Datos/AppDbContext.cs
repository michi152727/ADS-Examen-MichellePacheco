using Microsoft.EntityFrameworkCore;
using Salon_Backend.Datos.Models;

namespace Salon_Backend.Datos;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<CategoriaServicio> CategoriasServicio => Set<CategoriaServicio>();
    public DbSet<Servicio> Servicios => Set<Servicio>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Estilista> Estilistas => Set<Estilista>();
    public DbSet<Horario> Horarios => Set<Horario>();
    public DbSet<Cita> Citas => Set<Cita>();
    public DbSet<DetalleCita> DetallesCita => Set<DetalleCita>();
    public DbSet<Pago> Pagos => Set<Pago>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        modelBuilder.Entity<CategoriaServicio>().HasData(
            new CategoriaServicio { Id = 1, Nombre = "Cabello" },
            new CategoriaServicio { Id = 2, Nombre = "Color" },
            new CategoriaServicio { Id = 3, Nombre = "Uñas" },
            new CategoriaServicio { Id = 4, Nombre = "Maquillaje" },
            new CategoriaServicio { Id = 5, Nombre = "Tratamientos" });

        modelBuilder.Entity<Servicio>().HasData(
            new Servicio { Id = 1, Nombre = "Lavado", Descripcion = "Lavado profesional", DuracionMinutos = 30, Precio = 150m, Activo = true, CategoriaServicioId = 1 },
            new Servicio { Id = 2, Nombre = "Corte dama", Descripcion = "Corte para dama", DuracionMinutos = 60, Precio = 250m, Activo = true, CategoriaServicioId = 1 },
            new Servicio { Id = 3, Nombre = "Corte caballero", Descripcion = "Corte para caballero", DuracionMinutos = 45, Precio = 180m, Activo = true, CategoriaServicioId = 1 },
            new Servicio { Id = 4, Nombre = "Corte niño", Descripcion = "Corte infantil", DuracionMinutos = 40, Precio = 120m, Activo = true, CategoriaServicioId = 1 },
            new Servicio { Id = 5, Nombre = "Peinado", Descripcion = "Peinado para ocasión especial", DuracionMinutos = 60, Precio = 350m, Activo = true, CategoriaServicioId = 1 },
            new Servicio { Id = 6, Nombre = "Decoloración", Descripcion = "Decoloración profesional", DuracionMinutos = 180, Precio = 1200m, Activo = true, CategoriaServicioId = 2 },
            new Servicio { Id = 7, Nombre = "Mechas californianas", Descripcion = "Mechas con acabado californiano", DuracionMinutos = 180, Precio = 1800m, Activo = true, CategoriaServicioId = 2 },
            new Servicio { Id = 8, Nombre = "Balayage", Descripcion = "Balayage personalizado", DuracionMinutos = 210, Precio = 2200m, Activo = true, CategoriaServicioId = 2 },
            new Servicio { Id = 9, Nombre = "Tinte completo", Descripcion = "Aplicación de tinte completo", DuracionMinutos = 120, Precio = 900m, Activo = true, CategoriaServicioId = 2 },
            new Servicio { Id = 10, Nombre = "Retoque de raíz", Descripcion = "Retoque de crecimiento", DuracionMinutos = 90, Precio = 600m, Activo = true, CategoriaServicioId = 2 },
            new Servicio { Id = 11, Nombre = "Keratina", Descripcion = "Tratamiento de keratina", DuracionMinutos = 180, Precio = 1500m, Activo = true, CategoriaServicioId = 5 },
            new Servicio { Id = 12, Nombre = "Tratamiento hidratante", Descripcion = "Hidratación profunda", DuracionMinutos = 60, Precio = 600m, Activo = true, CategoriaServicioId = 5 },
            new Servicio { Id = 13, Nombre = "Manicure", Descripcion = "Manicure tradicional", DuracionMinutos = 45, Precio = 250m, Activo = true, CategoriaServicioId = 3 },
            new Servicio { Id = 14, Nombre = "Pedicure", Descripcion = "Pedicure tradicional", DuracionMinutos = 60, Precio = 300m, Activo = true, CategoriaServicioId = 3 },
            new Servicio { Id = 15, Nombre = "Maquillaje", Descripcion = "Maquillaje social", DuracionMinutos = 90, Precio = 800m, Activo = true, CategoriaServicioId = 4 });

        modelBuilder.Entity<Estilista>().HasData(
            new Estilista { Id = 1, Nombre = "Sofía Martínez", Especialidad = "Color y tratamientos", Telefono = "9999-1001", Activo = true, PorcentajeComision = 40m },
            new Estilista { Id = 2, Nombre = "Camila Reyes", Especialidad = "Cortes y peinados", Telefono = "9999-1002", Activo = true, PorcentajeComision = 40m },
            new Estilista { Id = 3, Nombre = "Daniela Flores", Especialidad = "Uñas y maquillaje", Telefono = "9999-1003", Activo = true, PorcentajeComision = 35m },
            new Estilista { Id = 4, Nombre = "Valeria Núñez", Especialidad = "Color y balayage", Telefono = "9999-1004", Activo = true, PorcentajeComision = 45m },
            new Estilista { Id = 5, Nombre = "Andrea Molina", Especialidad = "Tratamientos capilares", Telefono = "9999-1005", Activo = true, PorcentajeComision = 35m });

        modelBuilder.Entity<Cliente>().HasData(
            new Cliente { Id = 1, Nombre = "Ana López", Telefono = "9991-2001", Correo = "ana.lopez@example.com", FechaNacimiento = new DateTime(1990, 3, 15), Notas = "Prefiere productos sin fragancia" },
            new Cliente { Id = 2, Nombre = "María Gómez", Telefono = "9991-2002", Correo = "maria.gomez@example.com", FechaNacimiento = new DateTime(1988, 7, 22), Notas = "" },
            new Cliente { Id = 3, Nombre = "Carlos Hernández", Telefono = "9991-2003", Correo = "carlos.hernandez@example.com", FechaNacimiento = new DateTime(1985, 11, 8), Notas = "" },
            new Cliente { Id = 4, Nombre = "Laura Castillo", Telefono = "9991-2004", Correo = "laura.castillo@example.com", FechaNacimiento = new DateTime(1995, 1, 30), Notas = "" },
            new Cliente { Id = 5, Nombre = "Sofía Rivera", Telefono = "9991-2005", Correo = "sofia.rivera@example.com", FechaNacimiento = new DateTime(1992, 5, 12), Notas = "" },
            new Cliente { Id = 6, Nombre = "Jorge Martínez", Telefono = "9991-2006", Correo = "jorge.martinez@example.com", FechaNacimiento = new DateTime(1980, 9, 3), Notas = "" });

        var horarios = new List<Horario>();
        var horarioId = 1;
        foreach (var estilistaId in Enumerable.Range(1, 5))
        {
            foreach (var dia in new[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday })
            {
                horarios.Add(new Horario { Id = horarioId++, EstilistaId = estilistaId, DiaSemana = dia, HoraInicio = new TimeSpan(8, 0, 0), HoraFin = new TimeSpan(18, 0, 0) });
            }
        }
        modelBuilder.Entity<Horario>().HasData(horarios);

        modelBuilder.Entity<Cita>().HasData(
            new Cita { Id = 1, ClienteId = 1, EstilistaId = 1, Fecha = new DateTime(2026, 1, 12), HoraInicio = new TimeSpan(9, 0, 0), HoraFin = new TimeSpan(11, 0, 0), Estado = EstadoCita.Confirmada, Subtotal = 1500m, Isv = 225m, Total = 1725m, Observaciones = "" },
            new Cita { Id = 2, ClienteId = 2, EstilistaId = 2, Fecha = new DateTime(2026, 1, 13), HoraInicio = new TimeSpan(10, 0, 0), HoraFin = new TimeSpan(11, 0, 0), Estado = EstadoCita.Pendiente, Subtotal = 600m, Isv = 90m, Total = 690m, Observaciones = "" },
            new Cita { Id = 3, ClienteId = 3, EstilistaId = 3, Fecha = new DateTime(2026, 1, 14), HoraInicio = new TimeSpan(14, 0, 0), HoraFin = new TimeSpan(15, 30, 0), Estado = EstadoCita.Completada, Subtotal = 1350m, Isv = 202.50m, Total = 1552.50m, Observaciones = "" },
            new Cita { Id = 4, ClienteId = 4, EstilistaId = 4, Fecha = new DateTime(2026, 1, 15), HoraInicio = new TimeSpan(8, 0, 0), HoraFin = new TimeSpan(11, 30, 0), Estado = EstadoCita.Confirmada, Subtotal = 2200m, Isv = 330m, Total = 2530m, Observaciones = "" },
            new Cita { Id = 5, ClienteId = 5, EstilistaId = 1, Fecha = new DateTime(2026, 1, 17), HoraInicio = new TimeSpan(12, 0, 0), HoraFin = new TimeSpan(13, 30, 0), Estado = EstadoCita.Pendiente, Subtotal = 1200m, Isv = 180m, Total = 1380m, Observaciones = "" });

        modelBuilder.Entity<DetalleCita>().HasData(
            new DetalleCita { Id = 1, CitaId = 1, ServicioId = 6, Cantidad = 1, PrecioUnitario = 1200m, Subtotal = 1200m },
            new DetalleCita { Id = 2, CitaId = 1, ServicioId = 1, Cantidad = 2, PrecioUnitario = 150m, Subtotal = 300m },
            new DetalleCita { Id = 3, CitaId = 2, ServicioId = 12, Cantidad = 1, PrecioUnitario = 600m, Subtotal = 600m },
            new DetalleCita { Id = 4, CitaId = 3, ServicioId = 13, Cantidad = 1, PrecioUnitario = 250m, Subtotal = 250m },
            new DetalleCita { Id = 5, CitaId = 3, ServicioId = 14, Cantidad = 1, PrecioUnitario = 300m, Subtotal = 300m },
            new DetalleCita { Id = 6, CitaId = 3, ServicioId = 15, Cantidad = 1, PrecioUnitario = 800m, Subtotal = 800m },
            new DetalleCita { Id = 7, CitaId = 4, ServicioId = 8, Cantidad = 1, PrecioUnitario = 2200m, Subtotal = 2200m },
            new DetalleCita { Id = 8, CitaId = 5, ServicioId = 2, Cantidad = 1, PrecioUnitario = 250m, Subtotal = 250m },
            new DetalleCita { Id = 9, CitaId = 5, ServicioId = 5, Cantidad = 1, PrecioUnitario = 350m, Subtotal = 350m },
            new DetalleCita { Id = 10, CitaId = 5, ServicioId = 12, Cantidad = 1, PrecioUnitario = 600m, Subtotal = 600m });
    }
}