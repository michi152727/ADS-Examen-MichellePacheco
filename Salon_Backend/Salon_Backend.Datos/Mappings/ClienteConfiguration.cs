using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Salon_Backend.Datos.Models;

namespace Salon_Backend.Datos.Mappings;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Nombre).IsRequired().HasMaxLength(150);
        builder.Property(x => x.Telefono).IsRequired().HasMaxLength(25);
        builder.Property(x => x.Correo).IsRequired().HasMaxLength(150);
        builder.Property(x => x.FechaNacimiento).IsRequired();
        builder.Property(x => x.Notas).HasMaxLength(500);
    }
}
