using Agent.Engine.Domain.Entities;
using Agent.Engine.Domain.Repositories;
using Agent.Engine.Domain.ValueObjects.Email;
using Agent.Engine.Domain.ValueObjects.Ids;
using Agent.Engine.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Agent.Engine.Infrastructure.Persistence.Repositories;

internal sealed class EfUserRepository : IUserRepository
{
    private readonly AppDbContext _dbContext;

    public EfUserRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<User?> GetByIdAsync(UserId id, CancellationToken ct = default)
        => await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task<User?> GetByEmailAsync(UserEmail email, CancellationToken ct = default)
        => await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

    public async Task<bool> ExistsByEmailAsync(UserEmail email, CancellationToken ct = default)
        => await _dbContext.Users.AnyAsync(u => u.Email == email, ct);

    public async Task AddAsync(User user, CancellationToken ct = default)
        => await _dbContext.Users.AddAsync(user, ct);

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await _dbContext.SaveChangesAsync(ct);
}