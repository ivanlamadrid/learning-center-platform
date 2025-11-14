using ACME.LearningCenterPlatform.API.Dashboard.Domain.Model.Commands;
using ACME.LearningCenterPlatform.API.Dashboard.Domain.Model.ValueObjects;

namespace ACME.LearningCenterPlatform.API.Dashboard.Domain.Model.Aggregates;

/// <summary>
///     User Activity Log aggregate root
/// </summary>
/// <remarks>
///     This class represents a log entry for user activities in the platform.
///     It tracks what actions users perform for analytics purposes.
/// </remarks>
public partial class UserActivityLog
{
    /// <summary>
    ///     Default constructor for EF Core
    /// </summary>
    public UserActivityLog()
    {
        ActivityType = new ActivityType();
        Description = string.Empty;
    }

    /// <summary>
    ///     Constructor for creating a user activity log
    /// </summary>
    /// <param name="userId">The ID of the user performing the activity</param>
    /// <param name="activityType">The type of activity</param>
    /// <param name="description">Description of the activity</param>
    public UserActivityLog(int userId, string activityType, string description) : this()
    {
        UserId = userId;
        ActivityType = new ActivityType(activityType);
        Description = description;
        Timestamp = DateTime.UtcNow;
    }

    /// <summary>
    ///     Constructor from a command
    /// </summary>
    /// <param name="command">The log user activity command</param>
    public UserActivityLog(LogUserActivityCommand command)
        : this(command.UserId, command.ActivityType, command.Description)
    {
    }

    /// <summary>
    ///     Gets the unique identifier of the activity log
    /// </summary>
    public int Id { get; }

    /// <summary>
    ///     Gets the user ID who performed the activity
    /// </summary>
    public int UserId { get; private set; }

    /// <summary>
    ///     Gets the type of activity performed
    /// </summary>
    public ActivityType ActivityType { get; private set; }

    /// <summary>
    ///     Gets the description of the activity
    /// </summary>
    public string Description { get; private set; }

    /// <summary>
    ///     Gets the timestamp when the activity occurred
    /// </summary>
    public DateTime Timestamp { get; private set; }
}
