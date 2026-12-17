// Agent.Engine.Infrastructure/Persistence/Repositories/InMemoryUserSessionRepository.cs
using System.Collections.Concurrent;
using Agent.Engine.Domain.Entities.Sessions;
using Agent.Engine.Domain.Repositories;
using Agent.Engine.Domain.ValueObjects.Ids;

namespace Agent.Engine.Infrastructure.Persistence.Repositories;

public sealed class InMemoryUserSessionRepository : IUserSessionRepository
{
    private readonly ConcurrentDictionary<SessionId, UserSession> _sessions = new();

    public Task<UserSession?> GetByIdAsync(SessionId id, CancellationToken ct = default)
    {
        _sessions.TryGetValue(id, out var session);
        return Task.FromResult(session);
    }

    public Task SaveAsync(UserSession session, CancellationToken ct = default)
    {
        _sessions[session.Id] = session;
        return Task.CompletedTask;
    }
}