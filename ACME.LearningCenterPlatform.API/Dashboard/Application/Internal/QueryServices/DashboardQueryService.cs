using ACME.LearningCenterPlatform.API.Dashboard.Domain.Model.Aggregates;
using ACME.LearningCenterPlatform.API.Dashboard.Domain.Model.Queries;
using ACME.LearningCenterPlatform.API.Dashboard.Domain.Repositories;
using ACME.LearningCenterPlatform.API.Dashboard.Domain.Services;
using ACME.LearningCenterPlatform.API.IAM.Interfaces.ACL;
using ACME.LearningCenterPlatform.API.Profiles.Domain.Model.Queries;
using ACME.LearningCenterPlatform.API.Profiles.Domain.Services;
using ACME.LearningCenterPlatform.API.Publishing.Domain.Services;

namespace ACME.LearningCenterPlatform.API.Dashboard.Application.Internal.QueryServices;

/// <summary>
///     Dashboard Query Service implementation
/// </summary>
/// <remarks>
///     This service implements the query handlers for the Dashboard bounded context.
///     It handles all read operations (Queries) following the CQRS pattern.
///     It aggregates data from different bounded contexts (IAM, Profiles, Publishing).
/// </remarks>
public class DashboardQueryService(
    IUserActivityLogRepository userActivityLogRepository,
    IIamContextFacade iamContextFacade,
    IProfileQueryService profileQueryService,
    ITutorialQueryService tutorialQueryService)
    : IDashboardQueryService
{
    /// <inheritdoc />
    public async Task<object> Handle(GetDashboardSummaryQuery query)
    {
        // Get user information from IAM context
        var username = await iamContextFacade.FetchUsernameByUserId(query.UserId);

        // Get profile information
        var profile = await profileQueryService.Handle(new GetProfileByIdQuery(query.UserId));

        // Get activity statistics
        var totalActivities = await userActivityLogRepository.CountByUserIdAsync(query.UserId);
        var loginCount = await userActivityLogRepository.CountByUserIdAndTypeAsync(query.UserId, "Login");
        var viewTutorialCount = await userActivityLogRepository.CountByUserIdAndTypeAsync(
            query.UserId, "ViewTutorial");

        // Get recent activities (last 10)
        var recentActivities = await userActivityLogRepository.FindByUserIdAsync(query.UserId, 10);

        // Get all tutorials (you could filter by user if tutorials have userId)
        var allTutorials = await tutorialQueryService.Handle(
            new Publishing.Domain.Model.Queries.GetAllTutorialsQuery());

        // Create the dashboard summary object
        var dashboardSummary = new
        {
            UserId = query.UserId,
            Username = username,
            ProfileData = profile != null
                ? new
                {
                    profile.FullName,
                    profile.EmailAddress,
                    profile.StreetAddress
                }
                : null,
            Statistics = new
            {
                TotalActivities = totalActivities,
                LoginCount = loginCount,
                TutorialsViewedCount = viewTutorialCount,
                TotalTutorialsAvailable = allTutorials.Count()
            },
            RecentActivities = recentActivities.Select(a => new
            {
                a.Id,
                a.ActivityType.Type,
                a.Description,
                a.Timestamp
            }).ToList(),
            LastActivityDate = recentActivities.FirstOrDefault()?.Timestamp
        };

        return dashboardSummary;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<UserActivityLog>> Handle(GetUserActivityLogsQuery query)
    {
        return await userActivityLogRepository.FindByUserIdAsync(query.UserId, query.Limit);
    }

    /// <inheritdoc />
    public async Task<object> Handle(GetActivityStatisticsQuery query)
    {
        var userId = query.UserId;
        var startDate = query.StartDate ?? DateTime.UtcNow.AddMonths(-1);
        var endDate = query.EndDate ?? DateTime.UtcNow;

        // Get activities within date range
        var activities = await userActivityLogRepository.FindByUserIdAndDateRangeAsync(
            userId, startDate, endDate);

        // Group activities by type and count them
        var activityGroups = activities
            .GroupBy(a => a.ActivityType.Type)
            .Select(g => new
            {
                ActivityType = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(x => x.Count)
            .ToList();

        // Group activities by date
        var activitiesByDate = activities
            .GroupBy(a => a.Timestamp.Date)
            .Select(g => new
            {
                Date = g.Key,
                Count = g.Count()
            })
            .OrderBy(x => x.Date)
            .ToList();

        var statistics = new
        {
            Period = new
            {
                StartDate = startDate,
                EndDate = endDate
            },
            TotalActivities = activities.Count(),
            ActivityBreakdown = activityGroups,
            DailyActivity = activitiesByDate,
            AverageDailyActivities = activitiesByDate.Any()
                ? activitiesByDate.Average(x => x.Count)
                : 0,
            MostActiveDay = activitiesByDate.OrderByDescending(x => x.Count).FirstOrDefault()
        };

        return statistics;
    }
}
