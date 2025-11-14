using ACME.LearningCenterPlatform.API.Dashboard.Domain.Model.Aggregates;
using ACME.LearningCenterPlatform.API.Dashboard.Domain.Repositories;
using ACME.LearningCenterPlatform.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using ACME.LearningCenterPlatform.API.Shared.Infrastructure.Persistence.EFC.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ACME.LearningCenterPlatform.API.Dashboard.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
///     User Activity Log Repository implementation
/// </summary>
/// <remarks>
///     This repository implements the persistence operations for user activity logs
///     using Entity Framework Core.
/// </remarks>
public class UserActivityLogRepository(AppDbContext context)
    : BaseRepository<UserActivityLog>(context), IUserActivityLogRepository
{
    /// <inheritdoc />
    public async Task<IEnumerable<UserActivityLog>> FindByUserIdAsync(int userId, int? limit = null)
    {
        var query = Context.Set<UserActivityLog>()
            .Where(log => log.UserId == userId)
            .OrderByDescending(log => log.Timestamp);

        if (limit.HasValue)
            query = (IOrderedQueryable<UserActivityLog>)query.Take(limit.Value);

        return await query.ToListAsync();
    }

    /// <inheritdoc />
    public async Task<int> CountByUserIdAndTypeAsync(int userId, string activityType)
    {
        return await Context.Set<UserActivityLog>()
            .CountAsync(log => log.UserId == userId && log.ActivityType.Type == activityType);
    }

    /// <inheritdoc />
    public async Task<int> CountByUserIdAsync(int userId)
    {
        return await Context.Set<UserActivityLog>()
            .CountAsync(log => log.UserId == userId);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<UserActivityLog>> FindByUserIdAndDateRangeAsync(
        int userId,
        DateTime startDate,
        DateTime endDate)
    {
        return await Context.Set<UserActivityLog>()
            .Where(log => log.UserId == userId &&
                         log.Timestamp >= startDate &&
                         log.Timestamp <= endDate)
            .OrderByDescending(log => log.Timestamp)
            .ToListAsync();
    }
}
