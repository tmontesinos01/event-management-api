using EventManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventManagement.Infrastructure.Data.Configurations;

public sealed class CategoriaConfiguration : IEntityTypeConfiguration<Categoria>
{
    public void Configure(EntityTypeBuilder<Categoria> builder)
    {
        builder.Property(category => category.Nombre).HasMaxLength(150).IsRequired();
        builder.HasIndex(category => category.Nombre).IsUnique();
        builder.Property(category => category.IsDeleted).HasDefaultValue(false);
    }
}
