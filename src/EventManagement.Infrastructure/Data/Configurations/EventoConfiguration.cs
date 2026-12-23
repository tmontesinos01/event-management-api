using EventManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventManagement.Infrastructure.Data.Configurations;

public sealed class EventoConfiguration : IEntityTypeConfiguration<Evento>
{
    public void Configure(EntityTypeBuilder<Evento> builder)
    {
        builder.Property(evento => evento.Title).HasMaxLength(200).IsRequired();
        builder.Property(evento => evento.Description).HasMaxLength(4000);
        builder.Property(evento => evento.Address).HasMaxLength(500);
        builder.HasIndex(evento => evento.CategoryId);
        builder.HasIndex(evento => evento.CreatedBy);
        builder.Property(evento => evento.Likes).HasDefaultValue(0);
        builder.Property(evento => evento.Dislikes).HasDefaultValue(0);
        builder.Property(evento => evento.IsDeleted).HasDefaultValue(false);
        builder.HasOne(evento => evento.Category)
            .WithMany(category => category.Eventos)
            .HasForeignKey(evento => evento.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(evento => evento.Creator)
            .WithMany(user => user.EventosCreados)
            .HasForeignKey(evento => evento.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
