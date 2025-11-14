namespace ACME.LearningCenterPlatform.API.Dashboard.Domain.Model.Queries;

/// <summary>
///     Get Dashboard Summary Query
/// </summary>
/// <param name="UserId">The ID of the user whose dashboard summary to retrieve</param>
/// <remarks>
///     This query retrieves a comprehensive summary of the user's activities,
///     including statistics from different bounded contexts (Profiles, Publishing, etc.)
/// </remarks>
public record GetDashboardSummaryQuery(int UserId);
