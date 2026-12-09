using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Salon_Backend.Datos.Models;

namespace Salon_Backend.Datos.Mappings;

public class HorarioConfiguration : IEntityTypeConfiguration<Horario>
{
    public void Configure(EntityTypeBuilder<Horario> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.DiaSemana).HasConversion<string>().IsRequired().HasMaxLength(20);
        builder.Property(x => x.HoraInicio).IsRequired();
        builder.Property(x => x.HoraFin).IsRequired();
        builder.HasOne(x => x.Estilista)
            .WithMany(x => x.Horarios)
            .HasForeignKey(x => x.EstilistaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
