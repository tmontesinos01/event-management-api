using EventManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventManagement.Infrastructure.Data.Configurations;

public sealed class EventoVoteConfiguration : IEntityTypeConfiguration<EventoVote>
{
    public void Configure(EntityTypeBuilder<EventoVote> builder)
    {
        builder.HasIndex(vote => new { vote.EventoId, vote.UsuarioId }).IsUnique();
        builder.HasOne(vote => vote.Evento)
            .WithMany(evento => evento.Votes)
            .HasForeignKey(vote => vote.EventoId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(vote => vote.Usuario)
            .WithMany(user => user.Votos)
            .HasForeignKey(vote => vote.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
