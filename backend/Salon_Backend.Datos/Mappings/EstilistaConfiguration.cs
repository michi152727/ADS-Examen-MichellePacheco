using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Salon_Backend.Datos.Models;

namespace Salon_Backend.Datos.Mappings;

public class EstilistaConfiguration : IEntityTypeConfiguration<Estilista>
{
    public void Configure(EntityTypeBuilder<Estilista> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Nombre).IsRequired().HasMaxLength(150);
        builder.Property(x => x.Especialidad).IsRequired().HasMaxLength(150);
        builder.Property(x => x.Telefono).IsRequired().HasMaxLength(25);
        builder.Property(x => x.Activo).IsRequired();
        builder.Property(x => x.PorcentajeComision).HasColumnType("decimal(10,2)");
    }
}
