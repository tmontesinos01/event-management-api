using EventManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventManagement.Infrastructure.Data.Configurations;

public sealed class EventoImageConfiguration : IEntityTypeConfiguration<EventoImage>
{
    public void Configure(EntityTypeBuilder<EventoImage> builder)
    {
        builder.Property(image => image.Url).HasMaxLength(1024).IsRequired();
        builder.Property(image => image.MediaKind).HasMaxLength(16).HasDefaultValue("image").IsRequired();
        builder.HasOne(image => image.Evento)
            .WithMany(evento => evento.Images)
            .HasForeignKey(image => image.EventoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
