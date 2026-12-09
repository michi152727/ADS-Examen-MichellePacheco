using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Salon_Backend.Datos.Models;

namespace Salon_Backend.Datos.Mappings;

public class ServicioConfiguration : IEntityTypeConfiguration<Servicio>
{
    public void Configure(EntityTypeBuilder<Servicio> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Nombre).IsRequired().HasMaxLength(150);
        builder.Property(x => x.Descripcion).HasMaxLength(500);
        builder.Property(x => x.Precio).HasColumnType("decimal(10,2)");
        builder.Property(x => x.DuracionMinutos).IsRequired();
        builder.Property(x => x.Activo).IsRequired();
        builder.HasOne(x => x.CategoriaServicio)
            .WithMany(x => x.Servicios)
            .HasForeignKey(x => x.CategoriaServicioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
