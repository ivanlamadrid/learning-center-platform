namespace ACME.LearningCenterPlatform.API.Dashboard.Domain.Model.Queries;

/// <summary>
///     Get Activity Statistics Query
/// </summary>
/// <param name="UserId">The ID of the user whose statistics to retrieve</param>
/// <param name="StartDate">Optional start date for the statistics period</param>
/// <param name="EndDate">Optional end date for the statistics period</param>
/// <remarks>
///     This query retrieves statistical data about user activities over a period of time
/// </remarks>
public record GetActivityStatisticsQuery(int UserId, DateTime? StartDate = null, DateTime? EndDate = null);
