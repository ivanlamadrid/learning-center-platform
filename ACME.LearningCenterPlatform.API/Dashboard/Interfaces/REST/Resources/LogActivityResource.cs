namespace ACME.LearningCenterPlatform.API.Dashboard.Interfaces.REST.Resources;

/// <summary>
///     Log Activity Resource
/// </summary>
/// <remarks>
///     This resource represents the data needed to log a user activity.
///     It's used in the API request body.
/// </remarks>
/// <param name="ActivityType">The type of activity (e.g., "Login", "ViewTutorial")</param>
/// <param name="Description">A description of the activity performed</param>
public record LogActivityResource(string ActivityType, string Description);
