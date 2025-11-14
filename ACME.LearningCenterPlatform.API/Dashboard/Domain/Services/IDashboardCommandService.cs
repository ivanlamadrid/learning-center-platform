using ACME.LearningCenterPlatform.API.Dashboard.Domain.Model.Aggregates;
using ACME.LearningCenterPlatform.API.Dashboard.Domain.Model.Commands;

namespace ACME.LearningCenterPlatform.API.Dashboard.Domain.Services;

/// <summary>
///     Dashboard Command Service interface
/// </summary>
/// <remarks>
///     This service handles commands (write operations) for the Dashboard bounded context
/// </remarks>
public interface IDashboardCommandService
{
    /// <summary>
    ///     Handle log user activity command
    /// </summary>
    /// <param name="command">The command to log user activity</param>
    /// <returns>The created activity log</returns>
    Task<UserActivityLog?> Handle(LogUserActivityCommand command);
}
