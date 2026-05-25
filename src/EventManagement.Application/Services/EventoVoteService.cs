using EventManagement.Application.Interfaces;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Interfaces;

namespace EventManagement.Application.Services;

public class EventoVoteService : IEventoVoteService
{
    private readonly IUnitOfWork _unitOfWork;

    public EventoVoteService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> VoteLikeAsync(int eventoId, int usuarioId)
    {
        return await ProcessVoteAsync(eventoId, usuarioId, VoteType.Like);
    }

    public async Task<bool> VoteDislikeAsync(int eventoId, int usuarioId)
    {
        return await ProcessVoteAsync(eventoId, usuarioId, VoteType.Dislike);
    }

    private async Task<bool> ProcessVoteAsync(int eventoId, int usuarioId, VoteType newVoteType)
    {
        var evento = await _unitOfWork.Eventos.GetByIdAsync(eventoId);
        if (evento == null || evento.IsDeleted)
            throw new Exception("Evento no encontrado o no disponible.");

        var existingVote = await _unitOfWork.EventoVotes.GetByEventoAndUsuarioAsync(eventoId, usuarioId);

        if (existingVote != null)
        {
            // Idempotencia: si ya tiene el mismo voto, no hacemos nada
            if (existingVote.Type == newVoteType)
                return true;

            // Cambiar el tipo de voto: revertir el anterior y sumar al nuevo
            if (existingVote.Type == VoteType.Like)
            {
                evento.Likes--;
                evento.Dislikes++;
            }
            else
            {
                evento.Dislikes--;
                evento.Likes++;
            }

            existingVote.Type = newVoteType;
            existingVote.UpdatedAt = DateTime.UtcNow;
            
            _unitOfWork.EventoVotes.Update(existingVote);
        }
        else
        {
            // Crear nuevo voto
            var vote = new EventoVote
            {
                EventoId = eventoId,
                UsuarioId = usuarioId,
                Type = newVoteType,
                CreatedAt = DateTime.UtcNow
            };

            if (newVoteType == VoteType.Like)
                evento.Likes++;
            else
                evento.Dislikes++;

            await _unitOfWork.EventoVotes.AddAsync(vote);
        }

        // Guardamos el evento actualizado y el voto nuevo/modificado en la misma transacción
        _unitOfWork.Eventos.Update(evento);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ResetAllVotesAsync()
    {
        // 1. Eliminar todos los votos de la base de datos de forma rápida (si está disponible)
        await _unitOfWork.EventoVotes.RemoveAllAsync();

        // 2. Poner a 0 los contadores de todos los eventos
        var todosLosEventos = await _unitOfWork.Eventos.GetAllAsync();
        foreach (var evt in todosLosEventos)
        {
            if (evt.Likes > 0 || evt.Dislikes > 0)
            {
                evt.Likes = 0;
                evt.Dislikes = 0;
                _unitOfWork.Eventos.Update(evt);
            }
        }

        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    public Task<bool> VoteLikeAsync(string eventoId, string usuarioId)
    {
        throw new NotImplementedException();
    }

    public Task<bool> VoteDislikeAsync(string eventoId, string usuarioId)
    {
        throw new NotImplementedException();
    }
}
