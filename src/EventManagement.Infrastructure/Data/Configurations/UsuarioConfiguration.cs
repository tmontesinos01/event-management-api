using EventManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventManagement.Infrastructure.Data.Configurations;

public sealed class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.Property(user => user.Nombre).HasMaxLength(200).IsRequired();
        builder.Property(user => user.Email).HasMaxLength(320).IsRequired();
        builder.Property(user => user.Password).HasMaxLength(500).IsRequired();
        builder.HasIndex(user => user.Email).IsUnique();
        builder.Property(user => user.Activo).HasDefaultValue(true);
        builder.Property(user => user.IsLike).HasDefaultValue(true);
        builder.Property(user => user.GiveLike).HasDefaultValue(true);
        builder.HasOne(user => user.Perfil)
            .WithMany(profile => profile.Usuarios)
            .HasForeignKey(user => user.IdPerfil)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
