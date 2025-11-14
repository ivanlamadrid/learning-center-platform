namespace ACME.LearningCenterPlatform.API.Dashboard.Domain.Model.Queries;

/// <summary>
///     Get User Activity Logs Query
/// </summary>
/// <param name="UserId">The ID of the user whose activity logs to retrieve</param>
/// <param name="Limit">Optional limit on the number of logs to return (default: 50)</param>
/// <remarks>
///     This query retrieves the recent activity logs for a specific user
/// </remarks>
public record GetUserActivityLogsQuery(int UserId, int? Limit = 50);
