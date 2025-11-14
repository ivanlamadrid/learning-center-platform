using ACME.LearningCenterPlatform.API.Dashboard.Domain.Model.Aggregates;
using ACME.LearningCenterPlatform.API.Dashboard.Interfaces.REST.Resources;

namespace ACME.LearningCenterPlatform.API.Dashboard.Interfaces.REST.Transform;

/// <summary>
///     Assembler to transform UserActivityLog entity to ActivityLogResource
/// </summary>
/// <remarks>
///     This assembler follows the Data Transfer Object (DTO) pattern.
///     It transforms data from the Domain layer (Entity) to the REST layer (Resource).
/// </remarks>
public static class ActivityLogResourceFromEntityAssembler
{
    /// <summary>
    ///     Transform a UserActivityLog entity to an ActivityLogResource
    /// </summary>
    /// <param name="entity">The domain entity</param>
    /// <returns>An ActivityLogResource for the API response</returns>
    public static ActivityLogResource ToResourceFromEntity(UserActivityLog entity)
    {
        return new ActivityLogResource(
            entity.Id,
            entity.UserId,
            entity.ActivityType.Type,
            entity.Description,
            entity.Timestamp);
    }
}
