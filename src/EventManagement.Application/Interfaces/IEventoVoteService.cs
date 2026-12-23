namespace EventManagement.Application.Interfaces;

public interface IEventoVoteService
{
    Task<bool> VoteLikeAsync(int eventoId, int usuarioId);
    Task<bool> VoteDislikeAsync(int eventoId, int usuarioId);
    Task<bool> ResetAllVotesAsync();
}
