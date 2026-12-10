using Salon_Backend.Datos.Models;
using Salon_Backend.Logica.Constants;
using Salon_Backend.Logica.Exceptions;

namespace Salon_Backend.Logica.Domain;

public static class CitaDomainService
{
    public const decimal TasaIsv = 0.15m;

    public static void ValidarEstado(string estado)
    {
        if (!Enum.TryParse<EstadoCita>(estado, true, out _))
            throw new BadRequestException(Mensajes.EstadoInvalido);
    }

    public static void ValidarMetodoPago(string metodo)
    {
        if (!Enum.TryParse<MetodoPago>(metodo, true, out _))
            throw new BadRequestException(Mensajes.MetodoPagoInvalido);
    }

    public static void Calcular(Cita cita, IEnumerable<Servicio> servicios)
    {
        var serviciosPorId = servicios.ToDictionary(x => x.Id);
        var subtotal = 0m;
        var duracion = 0;
        foreach (var detalle in cita.Detalles)
        {
            var servicio = serviciosPorId[detalle.ServicioId];
            detalle.PrecioUnitario = servicio.Precio;
            detalle.Subtotal = servicio.Precio * detalle.Cantidad;
            subtotal += detalle.Subtotal;
            duracion += servicio.DuracionMinutos * detalle.Cantidad;
        }

        cita.Subtotal = subtotal;
        cita.Isv = Math.Round(subtotal * TasaIsv, 2);
        cita.Total = cita.Subtotal + cita.Isv;
        cita.HoraFin = cita.HoraInicio.Add(TimeSpan.FromMinutes(duracion));
    }

    public static void ValidarTraslape(Cita cita, IEnumerable<Cita> existentes)
    {
        if (existentes.Any(otra => otra.Id != cita.Id && otra.Fecha.Date == cita.Fecha.Date && cita.HoraInicio < otra.HoraFin && cita.HoraFin > otra.HoraInicio))
            throw new ConflictException(Mensajes.CitaTraslapada);
    }

    public static void ValidarHorarioLaboral(Cita cita, IEnumerable<Horario> horarios)
    {
        if (!horarios.Any(h => h.DiaSemana == cita.Fecha.DayOfWeek && cita.HoraInicio >= h.HoraInicio && cita.HoraFin <= h.HoraFin))
            throw new BadRequestException(Mensajes.FueraDeHorario);
    }
}
