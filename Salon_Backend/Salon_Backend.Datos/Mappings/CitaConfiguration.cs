using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Salon_Backend.Datos.Models;

namespace Salon_Backend.Datos.Mappings;

public class CitaConfiguration : IEntityTypeConfiguration<Cita>
{
    public void Configure(EntityTypeBuilder<Cita> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Estado).HasConversion<string>().IsRequired().HasMaxLength(20);
        builder.Property(x => x.Subtotal).HasColumnType("decimal(10,2)");
        builder.Property(x => x.Isv).HasColumnType("decimal(10,2)");
        builder.Property(x => x.Total).HasColumnType("decimal(10,2)");
        builder.Property(x => x.Observaciones).HasMaxLength(500);
        builder.HasOne(x => x.Cliente)
            .WithMany(x => x.Citas)
            .HasForeignKey(x => x.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Estilista)
            .WithMany(x => x.Citas)
            .HasForeignKey(x => x.EstilistaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
