using ACME.LearningCenterPlatform.API.Dashboard.Domain.Model.Aggregates;
using ACME.LearningCenterPlatform.API.Shared.Domain.Repositories;

namespace ACME.LearningCenterPlatform.API.Dashboard.Domain.Repositories;

/// <summary>
///     User Activity Log Repository interface
/// </summary>
/// <remarks>
///     This repository manages the persistence of user activity logs
/// </remarks>
public interface IUserActivityLogRepository : IBaseRepository<UserActivityLog>
{
    /// <summary>
    ///     Find activity logs by user ID
    /// </summary>
    /// <param name="userId">The user ID to search for</param>
    /// <param name="limit">Optional limit on the number of results</param>
    /// <returns>A collection of activity logs for the user</returns>
    Task<IEnumerable<UserActivityLog>> FindByUserIdAsync(int userId, int? limit = null);

    /// <summary>
    ///     Get activity count by type for a user
    /// </summary>
    /// <param name="userId">The user ID</param>
    /// <param name="activityType">The activity type to count</param>
    /// <returns>The count of activities of that type</returns>
    Task<int> CountByUserIdAndTypeAsync(int userId, string activityType);

    /// <summary>
    ///     Get total activity count for a user
    /// </summary>
    /// <param name="userId">The user ID</param>
    /// <returns>The total count of activities</returns>
    Task<int> CountByUserIdAsync(int userId);

    /// <summary>
    ///     Find activity logs by user ID within a date range
    /// </summary>
    /// <param name="userId">The user ID</param>
    /// <param name="startDate">The start date</param>
    /// <param name="endDate">The end date</param>
    /// <returns>A collection of activity logs within the date range</returns>
    Task<IEnumerable<UserActivityLog>> FindByUserIdAndDateRangeAsync(
        int userId,
        DateTime startDate,
        DateTime endDate);
}
