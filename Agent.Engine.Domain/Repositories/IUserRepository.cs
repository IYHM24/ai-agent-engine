using Agent.Engine.Domain.Entities;
using Agent.Engine.Domain.ValueObjects.Email;
using Agent.Engine.Domain.ValueObjects.Ids;

namespace Agent.Engine.Domain.Repositories;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(UserId id, CancellationToken ct = default);
    Task<User?> GetByEmailAsync(UserEmail email, CancellationToken ct = default);
    Task<bool> ExistsByEmailAsync(UserEmail email, CancellationToken ct = default);
    Task AddAsync(User user, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}


