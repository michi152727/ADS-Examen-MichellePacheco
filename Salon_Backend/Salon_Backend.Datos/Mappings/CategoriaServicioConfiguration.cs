using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Salon_Backend.Datos.Models;

namespace Salon_Backend.Datos.Mappings;

public class CategoriaServicioConfiguration : IEntityTypeConfiguration<CategoriaServicio>
{
    public void Configure(EntityTypeBuilder<CategoriaServicio> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Nombre).IsRequired().HasMaxLength(100);
    }
}
