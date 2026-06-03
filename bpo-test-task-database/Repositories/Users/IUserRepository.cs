using BpoTestTask.Database.Models;

namespace BpoTestTask.Database.Repositories;

public interface IUserRepository : IRepositoryBase<User>
{
    Task<User?> GetByLoginAsync(
        string login,
        CancellationToken cancellationToken = default);

    Task<User?> GetByIdWithCustomerAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<List<User>> GetPageWithCustomersAsync(
        int page,
        int size,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByLoginAsync(
        string login,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default);

    Task<UserSession> CreateSessionAsync(
        UserSession session,
        CancellationToken cancellationToken = default);

    Task<UserSession?> GetSessionByRefreshTokenAsync(
        string token,
        CancellationToken cancellationToken = default);

    Task<UserSession> UpdateSessionAsync(
        UserSession session,
        CancellationToken cancellationToken = default);

    Task<int> DeleteSessionByRefreshTokenAsync(
        string token,
        CancellationToken cancellationToken = default);

    Task<int> DeleteExpiredSessionsAsync(
        DateTime utcNow,
        CancellationToken cancellationToken = default);
}
