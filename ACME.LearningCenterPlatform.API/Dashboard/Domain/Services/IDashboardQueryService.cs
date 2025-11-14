using ACME.LearningCenterPlatform.API.Dashboard.Domain.Model.Aggregates;
using ACME.LearningCenterPlatform.API.Dashboard.Domain.Model.Queries;

namespace ACME.LearningCenterPlatform.API.Dashboard.Domain.Services;

/// <summary>
///     Dashboard Query Service interface
/// </summary>
/// <remarks>
///     This service handles queries (read operations) for the Dashboard bounded context
/// </remarks>
public interface IDashboardQueryService
{
    /// <summary>
    ///     Handle get dashboard summary query
    /// </summary>
    /// <param name="query">The query to get dashboard summary</param>
    /// <returns>A dashboard summary object containing aggregated statistics</returns>
    Task<object> Handle(GetDashboardSummaryQuery query);

    /// <summary>
    ///     Handle get user activity logs query
    /// </summary>
    /// <param name="query">The query to get user activity logs</param>
    /// <returns>A collection of user activity logs</returns>
    Task<IEnumerable<UserActivityLog>> Handle(GetUserActivityLogsQuery query);

    /// <summary>
    ///     Handle get activity statistics query
    /// </summary>
    /// <param name="query">The query to get activity statistics</param>
    /// <returns>Statistics about user activities</returns>
    Task<object> Handle(GetActivityStatisticsQuery query);
}
