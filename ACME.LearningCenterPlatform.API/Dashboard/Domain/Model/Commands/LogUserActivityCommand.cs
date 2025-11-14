namespace ACME.LearningCenterPlatform.API.Dashboard.Domain.Model.Commands;

/// <summary>
///     Log User Activity Command
/// </summary>
/// <param name="UserId">The ID of the user performing the activity</param>
/// <param name="ActivityType">The type of activity (e.g., "Login", "ViewTutorial")</param>
/// <param name="Description">A description of the activity performed</param>
public record LogUserActivityCommand(int UserId, string ActivityType, string Description);
