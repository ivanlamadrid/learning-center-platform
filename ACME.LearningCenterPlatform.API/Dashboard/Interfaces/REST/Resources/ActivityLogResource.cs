namespace ACME.LearningCenterPlatform.API.Dashboard.Interfaces.REST.Resources;

/// <summary>
///     Activity Log Resource
/// </summary>
/// <remarks>
///     This resource represents a user activity log in the API response.
/// </remarks>
/// <param name="Id">The unique identifier of the activity log</param>
/// <param name="UserId">The ID of the user who performed the activity</param>
/// <param name="ActivityType">The type of activity</param>
/// <param name="Description">The description of the activity</param>
/// <param name="Timestamp">When the activity occurred</param>
public record ActivityLogResource(
    int Id,
    int UserId,
    string ActivityType,
    string Description,
    DateTime Timestamp);
