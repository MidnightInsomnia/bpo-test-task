using Microsoft.EntityFrameworkCore;
using BpoTestTask.Database.Repositories;
using BpoTestTask.Database.Models;
using BpoTestTask.Models.Common;

namespace BpoTestTask.Database.Repositories;

public class UserRepository(AppDbContext context) : RepositoryBase<User>(context), IUserRepository
{
    public async Task<User?> GetByLoginAsync(
        string login,
        CancellationToken cancellationToken = default)
    {
        return await Context.Users
            .FirstOrDefaultAsync(x => x.Login == login, cancellationToken);
    }

    public async Task<User?> GetByIdWithCustomerAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await Context.Users
            .Include(x => x.Customer)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<List<User>> GetPageWithCustomersAsync(
        int page,
        int size,
        CancellationToken cancellationToken = default)
    {
        if (page < 1)
        {
            page = 1;
        }

        if (size is < 1 or > PaginationDefaults.MaxPageSize)
        {
            size = PaginationDefaults.DefaultPageSize;
        }

        return await Context.Users
            .Include(x => x.Customer)
            .OrderBy(x => x.Login)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByLoginAsync(
        string login,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        return await Context.Users
            .AnyAsync(
                x => x.Login == login &&
                     (!excludeId.HasValue || x.Id != excludeId.Value),
                cancellationToken);
    }

    public async Task<UserSession> CreateSessionAsync(
        UserSession session,
        CancellationToken cancellationToken = default)
    {
        if (session is null)
        {
            throw new ArgumentNullException(nameof(session));
        }

        await Context.UserSessions.AddAsync(session, cancellationToken);
        await Context.SaveChangesAsync(cancellationToken);

        return session;
    }

    public async Task<UserSession?> GetSessionByRefreshTokenAsync(
        string token,
        CancellationToken cancellationToken = default)
    {
        return await Context.UserSessions
            .Include(x => x.User)
            .FirstOrDefaultAsync(
                x => x.RefreshToken == token,
                cancellationToken);
    }

    public async Task<UserSession> UpdateSessionAsync(
        UserSession session,
        CancellationToken cancellationToken = default)
    {
        if (session is null)
        {
            throw new ArgumentNullException(nameof(session));
        }

        Context.UserSessions.Update(session);
        await Context.SaveChangesAsync(cancellationToken);

        return session;
    }

    public async Task<int> DeleteSessionByRefreshTokenAsync(
        string token,
        CancellationToken cancellationToken = default)
    {
        return await Context.UserSessions
            .Where(x => x.RefreshToken == token)
            .ExecuteDeleteAsync(cancellationToken);
    }

    public async Task<int> DeleteExpiredSessionsAsync(
        DateTime utcNow,
        CancellationToken cancellationToken = default)
    {
        return await Context.UserSessions
            .Where(x => x.RefreshTokenExpiry <= utcNow)
            .ExecuteDeleteAsync(cancellationToken);
    }
}
