using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Salon_Backend.Datos.Models;

namespace Salon_Backend.Datos.Mappings;

public class DetalleCitaConfiguration : IEntityTypeConfiguration<DetalleCita>
{
    public void Configure(EntityTypeBuilder<DetalleCita> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Cantidad).IsRequired();
        builder.Property(x => x.PrecioUnitario).HasColumnType("decimal(10,2)");
        builder.Property(x => x.Subtotal).HasColumnType("decimal(10,2)");
        builder.HasOne(x => x.Cita)
            .WithMany(x => x.Detalles)
            .HasForeignKey(x => x.CitaId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Servicio)
            .WithMany(x => x.DetallesCita)
            .HasForeignKey(x => x.ServicioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
