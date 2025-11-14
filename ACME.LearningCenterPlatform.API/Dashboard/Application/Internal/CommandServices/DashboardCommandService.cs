using ACME.LearningCenterPlatform.API.Dashboard.Domain.Model.Aggregates;
using ACME.LearningCenterPlatform.API.Dashboard.Domain.Model.Commands;
using ACME.LearningCenterPlatform.API.Dashboard.Domain.Repositories;
using ACME.LearningCenterPlatform.API.Dashboard.Domain.Services;
using ACME.LearningCenterPlatform.API.Shared.Domain.Repositories;

namespace ACME.LearningCenterPlatform.API.Dashboard.Application.Internal.CommandServices;

/// <summary>
///     Dashboard Command Service implementation
/// </summary>
/// <remarks>
///     This service implements the command handlers for the Dashboard bounded context.
///     It handles all write operations (Commands) following the CQRS pattern.
/// </remarks>
public class DashboardCommandService(
    IUserActivityLogRepository userActivityLogRepository,
    IUnitOfWork unitOfWork)
    : IDashboardCommandService
{
    /// <inheritdoc />
    public async Task<UserActivityLog?> Handle(LogUserActivityCommand command)
    {
        // Create the activity log from the command
        var activityLog = new UserActivityLog(command);

        try
        {
            // Persist the activity log
            await userActivityLogRepository.AddAsync(activityLog);
            await unitOfWork.CompleteAsync();

            return activityLog;
        }
        catch (Exception e)
        {
            // In production, use proper logging (ILogger)
            Console.WriteLine($"Error logging user activity: {e.Message}");
            return null;
        }
    }
}
