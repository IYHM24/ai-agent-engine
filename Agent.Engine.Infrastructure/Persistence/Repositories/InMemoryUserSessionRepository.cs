// Agent.Engine.Infrastructure/Persistence/Repositories/InMemoryUserSessionRepository.cs
using System.Collections.Concurrent;
using Agent.Engine.Domain.Entities.Sessions;
using Agent.Engine.Domain.Repositories;
using Agent.Engine.Domain.ValueObjects.Ids;

namespace Agent.Engine.Infrastructure.Persistence.Repositories;

/// <summary>
/// Persistencia de la sesion - Datos en memoria
/// </summary>
public sealed class InMemoryUserSessionRepository : IUserSessionRepository
{

    /// <summary>
    /// Diccionario temporal de las sesiones
    /// </summary>
    private readonly ConcurrentDictionary<SessionId, UserSession> _sessions = new();

    /// <summary>
    /// Obtener la sesion guardada en memoria
    /// </summary>
    /// <param name="id"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    public Task<UserSession?> GetByIdAsync(SessionId id, CancellationToken ct = default)
    {
        _sessions.TryGetValue(id, out var session);
        return Task.FromResult(session);
    }

    /// <summary>
    /// Crear una nueva sesion en memoria
    /// </summary>
    /// <param name="session"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    public Task SaveAsync(UserSession session, CancellationToken ct = default)
    {
        _sessions[session.Id] = session;
        return Task.CompletedTask;
    }
}