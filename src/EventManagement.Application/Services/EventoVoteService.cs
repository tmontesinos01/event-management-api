using EventManagement.Application.Interfaces;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Interfaces;
using EventManagement.Application.Exceptions;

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
        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            var evento = await _unitOfWork.Eventos.GetByIdForUpdateAsync(eventoId);
            if (evento == null || evento.IsDeleted)
                throw AppException.NotFound("Evento", eventoId);

            var eventVotes = (await _unitOfWork.EventoVotes.GetByEventoIdAsync(eventoId)).ToList();
            var existingVote = eventVotes.FirstOrDefault(vote => vote.UsuarioId == usuarioId);
            if (existingVote != null)
            {
                if (existingVote.Type != newVoteType)
                {
                    existingVote.Type = newVoteType;
                    existingVote.UpdatedAt = DateTime.UtcNow;
                    _unitOfWork.EventoVotes.Update(existingVote);
                }
            }
            else
            {
                var vote = new EventoVote
                {
                    EventoId = eventoId,
                    UsuarioId = usuarioId,
                    Type = newVoteType,
                    CreatedAt = DateTime.UtcNow
                };
                await _unitOfWork.EventoVotes.AddAsync(vote);
                eventVotes.Add(vote);
            }

            evento.Likes = eventVotes.Count(vote => vote.Type == VoteType.Like);
            evento.Dislikes = eventVotes.Count(vote => vote.Type == VoteType.Dislike);
            _unitOfWork.Eventos.Update(evento);
        });

        return true;
    }

    public async Task<bool> ResetAllVotesAsync()
    {
        await _unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            var todosLosEventos = await _unitOfWork.Eventos.GetAllForUpdateAsync();
            await _unitOfWork.EventoVotes.RemoveAllAsync();
            foreach (var evt in todosLosEventos)
            {
                evt.Likes = 0;
                evt.Dislikes = 0;
                _unitOfWork.Eventos.Update(evt);
            }
        });

        return true;
    }

}
