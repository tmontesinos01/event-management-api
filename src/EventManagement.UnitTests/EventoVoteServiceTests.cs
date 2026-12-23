using EventManagement.Application.Services;
using EventManagement.Domain.Entities;
using EventManagement.Domain.Interfaces;
using Moq;

namespace EventManagement.UnitTests;

public class EventoVoteServiceTests
{
    [Fact]
    public async Task VoteLikeAsync_AddsVoteAndIncrementsCounterInsideTransaction()
    {
        var (unit, events, votes, service) = CreateService();
        var evento = new Evento { Id = 7, CreatedBy = 1 };
        events.Setup(repository => repository.GetByIdForUpdateAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync(evento);
        votes.Setup(repository => repository.GetByEventoIdAsync(7)).ReturnsAsync(Array.Empty<EventoVote>());
        votes.Setup(repository => repository.AddAsync(It.IsAny<EventoVote>())).Returns(Task.CompletedTask);

        await service.VoteLikeAsync(7, 3);

        Assert.Equal(1, evento.Likes);
        votes.Verify(repository => repository.AddAsync(It.Is<EventoVote>(
            vote => vote.EventoId == 7 && vote.UsuarioId == 3 && vote.Type == VoteType.Like)), Times.Once);
        unit.Verify(value => value.ExecuteInTransactionAsync(
            It.IsAny<Func<Task>>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RepeatingSameVoteDoesNotIncrementCounterAgain()
    {
        var (_, events, votes, service) = CreateService();
        var evento = new Evento { Id = 7, Likes = 1 };
        var vote = new EventoVote { EventoId = 7, UsuarioId = 3, Type = VoteType.Like };
        events.Setup(repository => repository.GetByIdForUpdateAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync(evento);
        votes.Setup(repository => repository.GetByEventoIdAsync(7)).ReturnsAsync([vote]);

        await service.VoteLikeAsync(7, 3);

        Assert.Equal(1, evento.Likes);
        votes.Verify(repository => repository.AddAsync(It.IsAny<EventoVote>()), Times.Never);
    }

    [Fact]
    public async Task ChangingVoteMovesCounterFromLikeToDislike()
    {
        var (_, events, votes, service) = CreateService();
        var evento = new Evento { Id = 7, Likes = 1 };
        var vote = new EventoVote { EventoId = 7, UsuarioId = 3, Type = VoteType.Like };
        events.Setup(repository => repository.GetByIdForUpdateAsync(7, It.IsAny<CancellationToken>()))
            .ReturnsAsync(evento);
        votes.Setup(repository => repository.GetByEventoIdAsync(7)).ReturnsAsync([vote]);

        await service.VoteDislikeAsync(7, 3);

        Assert.Equal(0, evento.Likes);
        Assert.Equal(1, evento.Dislikes);
        Assert.Equal(VoteType.Dislike, vote.Type);
        votes.Verify(repository => repository.Update(vote), Times.Once);
    }

    private static (Mock<IUnitOfWork>, Mock<IEventoRepository>, Mock<IEventoVoteRepository>, EventoVoteService) CreateService()
    {
        var unit = new Mock<IUnitOfWork>();
        var events = new Mock<IEventoRepository>();
        var votes = new Mock<IEventoVoteRepository>();
        unit.Setup(value => value.Eventos).Returns(events.Object);
        unit.Setup(value => value.EventoVotes).Returns(votes.Object);
        unit.Setup(value => value.ExecuteInTransactionAsync(
                It.IsAny<Func<Task>>(), It.IsAny<CancellationToken>()))
            .Returns((Func<Task> operation, CancellationToken _) => operation());
        return (unit, events, votes, new EventoVoteService(unit.Object));
    }
}
