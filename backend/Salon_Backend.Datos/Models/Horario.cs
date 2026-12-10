namespace Salon_Backend.Datos.Models;

public class Horario
{
    public int Id { get; set; }
    public int EstilistaId { get; set; }
    public DayOfWeek DiaSemana { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFin { get; set; }

    public Estilista Estilista { get; set; } = null!;
}
