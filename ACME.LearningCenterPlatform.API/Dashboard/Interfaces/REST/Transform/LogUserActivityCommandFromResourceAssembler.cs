using ACME.LearningCenterPlatform.API.Dashboard.Domain.Model.Commands;
using ACME.LearningCenterPlatform.API.Dashboard.Interfaces.REST.Resources;

namespace ACME.LearningCenterPlatform.API.Dashboard.Interfaces.REST.Transform;

/// <summary>
///     Assembler to transform LogActivityResource to LogUserActivityCommand
/// </summary>
/// <remarks>
///     This assembler follows the Data Transfer Object (DTO) pattern.
///     It transforms data from the REST layer (Resource) to the Domain layer (Command).
/// </remarks>
public static class LogUserActivityCommandFromResourceAssembler
{
    /// <summary>
    ///     Transform a LogActivityResource to a LogUserActivityCommand
    /// </summary>
    /// <param name="resource">The resource from the API request</param>
    /// <param name="userId">The ID of the authenticated user</param>
    /// <returns>A LogUserActivityCommand</returns>
    public static LogUserActivityCommand ToCommandFromResource(LogActivityResource resource, int userId)
    {
        return new LogUserActivityCommand(userId, resource.ActivityType, resource.Description);
    }
}
