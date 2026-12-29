// Agent.Engine.Domain/Repositories/IUserSessionRepository.cs
using Agent.Engine.Domain.Entities.Sessions;
using Agent.Engine.Domain.ValueObjects.Ids;

namespace Agent.Engine.Domain.Repositories;

/// <summary>
/// Repositorio de sesion
/// </summary>
public interface IUserSessionRepository
{
    Task<UserSession?> GetByIdAsync(SessionId id, CancellationToken ct = default);
    Task SaveAsync(UserSession session, CancellationToken ct = default);
}