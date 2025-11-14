namespace ACME.LearningCenterPlatform.API.Dashboard.Domain.Model.ValueObjects;

/// <summary>
///     Activity Type value object
/// </summary>
/// <remarks>
///     This value object represents the different types of activities a user can perform.
///     Examples: "Login", "ViewTutorial", "CreateProfile", "CompleteTutorial"
/// </remarks>
public record ActivityType
{
    /// <summary>
    ///     Default constructor for EF Core
    /// </summary>
    public ActivityType()
    {
        Type = string.Empty;
    }

    /// <summary>
    ///     Constructor with activity type
    /// </summary>
    /// <param name="type">The activity type string</param>
    public ActivityType(string type)
    {
        if (string.IsNullOrWhiteSpace(type))
            throw new ArgumentException("Activity type cannot be empty", nameof(type));

        Type = type;
    }

    /// <summary>
    ///     Gets the activity type
    /// </summary>
    public string Type { get; init; }

    // Predefined activity types
    public static ActivityType Login => new("Login");
    public static ActivityType Logout => new("Logout");
    public static ActivityType ViewTutorial => new("ViewTutorial");
    public static ActivityType CreateProfile => new("CreateProfile");
    public static ActivityType UpdateProfile => new("UpdateProfile");
    public static ActivityType ViewDashboard => new("ViewDashboard");
}
