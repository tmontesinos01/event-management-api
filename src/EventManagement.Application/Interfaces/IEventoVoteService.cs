namespace EventManagement.Application.Interfaces;

public interface IEventoVoteService
{
    Task<bool> VoteLikeAsync(string eventoId, string usuarioId);
    Task<bool> VoteDislikeAsync(string eventoId, string usuarioId);
    Task<bool> ResetAllVotesAsync();
}
