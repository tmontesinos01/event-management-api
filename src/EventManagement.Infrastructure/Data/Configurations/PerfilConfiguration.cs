using EventManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventManagement.Infrastructure.Data.Configurations;

public sealed class PerfilConfiguration : IEntityTypeConfiguration<Perfil>
{
    public void Configure(EntityTypeBuilder<Perfil> builder)
    {
        builder.Property(profile => profile.Nombre).HasMaxLength(150).IsRequired();
        builder.HasIndex(profile => profile.Nombre).IsUnique();
        builder.HasData(
            new Perfil { Id = 1, Nombre = "Usuario" },
            new Perfil { Id = 2, Nombre = "Admin" });
    }
}
