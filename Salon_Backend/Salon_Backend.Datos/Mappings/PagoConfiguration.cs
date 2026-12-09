using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Salon_Backend.Datos.Models;

namespace Salon_Backend.Datos.Mappings;

public class PagoConfiguration : IEntityTypeConfiguration<Pago>
{
    public void Configure(EntityTypeBuilder<Pago> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Metodo).HasConversion<string>().IsRequired().HasMaxLength(20);
        builder.Property(x => x.Monto).HasColumnType("decimal(10,2)");
        builder.Property(x => x.Fecha).IsRequired();
        builder.Property(x => x.EsAnticipo).IsRequired();
        builder.HasIndex(x => x.CitaId).IsUnique();
        builder.HasOne(x => x.Cita)
            .WithOne(x => x.Pago)
            .HasForeignKey<Pago>(x => x.CitaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
