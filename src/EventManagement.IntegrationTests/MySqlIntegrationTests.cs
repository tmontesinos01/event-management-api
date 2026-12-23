using EventManagement.Application.Services;
using EventManagement.Domain.Entities;
using EventManagement.Infrastructure.Data;
using EventManagement.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;

namespace EventManagement.IntegrationTests;

public sealed class MySqlFactAttribute : FactAttribute
{
    public MySqlFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("MYSQL_TEST_CONNECTION")))
            Skip = "Set MYSQL_TEST_CONNECTION to a disposable MySQL database whose name ends in _test.";
    }
}

public class MySqlIntegrationTests
{
    [MySqlFact]
    public async Task MigrationsAndConcurrentVotesKeepCountersConsistent()
    {
        var connectionString = Environment.GetEnvironmentVariable("MYSQL_TEST_CONNECTION")!;
        var parsed = new MySqlConnectionStringBuilder(connectionString);
        if (!parsed.Database.EndsWith("_test", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Integration tests require a disposable database name ending in _test.");

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseMySQL(connectionString, mysql => mysql.EnableRetryOnFailure(3, TimeSpan.FromSeconds(3), null))
            .Options;

        await using (var setup = new AppDbContext(options))
        {
            await setup.Database.MigrateAsync();
        }

        var suffix = Guid.NewGuid().ToString("N");
        int userId;
        int eventId;
        int categoryId;
        await using (var setup = new AppDbContext(options))
        {
            var user = new Usuario
            {
                Nombre = "Integration",
                Email = $"integration-{suffix}@example.test",
                Password = "test-hash",
                IdPerfil = 1,
                Activo = true
            };
            var category = new Categoria { Nombre = $"category-{suffix}" };
            setup.Usuarios.Add(user);
            setup.Categorias.Add(category);
            await setup.SaveChangesAsync();

            var evento = new Evento
            {
                Title = "Concurrency test",
                CreatedBy = user.Id,
                CategoryId = category.Id,
                DateFrom = DateTime.UtcNow,
                DateTo = DateTime.UtcNow.AddHours(1)
            };
            setup.Eventos.Add(evento);
            await setup.SaveChangesAsync();
            userId = user.Id;
            eventId = evento.Id;
            categoryId = category.Id;
        }

        try
        {
            var repeatedVotes = Enumerable.Range(0, 8).Select(async _ =>
            {
                await using var context = new AppDbContext(options);
                var service = new EventoVoteService(new UnitOfWork(context));
                await service.VoteLikeAsync(eventId, userId);
            });
            await Task.WhenAll(repeatedVotes);

            await using var verify = new AppDbContext(options);
            var persistedEvent = await verify.Eventos.SingleAsync(item => item.Id == eventId);
            var votes = await verify.EventoVotes.Where(vote => vote.EventoId == eventId).ToListAsync();
            Assert.Single(votes);
            Assert.Equal(1, persistedEvent.Likes);
            Assert.Equal(0, persistedEvent.Dislikes);

            var resetAndVote = Task.Run(async () =>
            {
                await using var context = new AppDbContext(options);
                await new EventoVoteService(new UnitOfWork(context)).ResetAllVotesAsync();
            });
            var anotherVote = Task.Run(async () =>
            {
                await using var context = new AppDbContext(options);
                await new EventoVoteService(new UnitOfWork(context)).VoteDislikeAsync(eventId, userId);
            });
            await Task.WhenAll(resetAndVote, anotherVote);

            await using var finalCheck = new AppDbContext(options);
            var finalEvent = await finalCheck.Eventos.SingleAsync(item => item.Id == eventId);
            var finalVotes = await finalCheck.EventoVotes.Where(vote => vote.EventoId == eventId).ToListAsync();
            Assert.Equal(finalVotes.Count(vote => vote.Type == VoteType.Like), finalEvent.Likes);
            Assert.Equal(finalVotes.Count(vote => vote.Type == VoteType.Dislike), finalEvent.Dislikes);
        }
        finally
        {
            await using var cleanup = new AppDbContext(options);
            var evento = await cleanup.Eventos.SingleOrDefaultAsync(item => item.Id == eventId);
            if (evento != null) cleanup.Eventos.Remove(evento);
            var category = await cleanup.Categorias.SingleOrDefaultAsync(item => item.Id == categoryId);
            if (category != null) cleanup.Categorias.Remove(category);
            var user = await cleanup.Usuarios.SingleOrDefaultAsync(item => item.Id == userId);
            if (user != null) cleanup.Usuarios.Remove(user);
            await cleanup.SaveChangesAsync();
        }
    }
}
