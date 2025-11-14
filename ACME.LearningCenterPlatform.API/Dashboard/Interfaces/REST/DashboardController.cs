using System.Net.Mime;
using ACME.LearningCenterPlatform.API.Dashboard.Domain.Model.Queries;
using ACME.LearningCenterPlatform.API.Dashboard.Domain.Services;
using ACME.LearningCenterPlatform.API.Dashboard.Interfaces.REST.Resources;
using ACME.LearningCenterPlatform.API.Dashboard.Interfaces.REST.Transform;
using ACME.LearningCenterPlatform.API.IAM.Domain.Model.Aggregates;
using ACME.LearningCenterPlatform.API.IAM.Infrastructure.Pipeline.Middleware.Attributes;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace ACME.LearningCenterPlatform.API.Dashboard.Interfaces.REST;

/// <summary>
///     Dashboard Controller
/// </summary>
/// <remarks>
///     This controller exposes the Dashboard API endpoints.
///     It handles HTTP requests and delegates to the appropriate services.
///     All endpoints require authentication (JWT token).
/// </remarks>
[Authorize]  // All endpoints require authentication
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Available Dashboard endpoints for analytics and user activity tracking")]
public class DashboardController(
    IDashboardCommandService dashboardCommandService,
    IDashboardQueryService dashboardQueryService)
    : ControllerBase
{
    /// <summary>
    ///     Get dashboard summary for the authenticated user
    /// </summary>
    /// <returns>A comprehensive dashboard summary with statistics and recent activities</returns>
    [HttpGet("summary")]
    [SwaggerOperation(
        Summary = "Get dashboard summary",
        Description = "Retrieves a comprehensive summary of the user's activities and statistics from all bounded contexts",
        OperationId = "GetDashboardSummary")]
    [SwaggerResponse(StatusCodes.Status200OK, "Dashboard summary retrieved successfully", typeof(object))]
    [SwaggerResponse(StatusCodes.Status401Unauthorized, "User is not authenticated")]
    public async Task<IActionResult> GetDashboardSummary()
    {
        // Get the authenticated user from the middleware context
        var authenticatedUser = HttpContext.Items["User"] as User;

        if (authenticatedUser == null)
            return Unauthorized(new { message = "User is not authenticated" });

        // Query the dashboard summary
        var query = new GetDashboardSummaryQuery(authenticatedUser.Id);
        var summary = await dashboardQueryService.Handle(query);

        return Ok(summary);
    }

    /// <summary>
    ///     Get activity logs for the authenticated user
    /// </summary>
    /// <param name="limit">Optional limit on the number of logs to return (default: 50)</param>
    /// <returns>A list of recent activity logs</returns>
    [HttpGet("activities")]
    [SwaggerOperation(
        Summary = "Get user activity logs",
        Description = "Retrieves the recent activity logs for the authenticated user",
        OperationId = "GetUserActivityLogs")]
    [SwaggerResponse(StatusCodes.Status200OK, "Activity logs retrieved successfully",
        typeof(IEnumerable<ActivityLogResource>))]
    [SwaggerResponse(StatusCodes.Status401Unauthorized, "User is not authenticated")]
    public async Task<IActionResult> GetUserActivityLogs([FromQuery] int? limit = 50)
    {
        // Get the authenticated user from the middleware context
        var authenticatedUser = HttpContext.Items["User"] as User;

        if (authenticatedUser == null)
            return Unauthorized(new { message = "User is not authenticated" });

        // Query the activity logs
        var query = new GetUserActivityLogsQuery(authenticatedUser.Id, limit);
        var activityLogs = await dashboardQueryService.Handle(query);

        // Transform to resources
        var resources = activityLogs.Select(ActivityLogResourceFromEntityAssembler.ToResourceFromEntity);

        return Ok(resources);
    }

    /// <summary>
    ///     Get activity statistics for the authenticated user
    /// </summary>
    /// <param name="startDate">Optional start date for the statistics period</param>
    /// <param name="endDate">Optional end date for the statistics period</param>
    /// <returns>Statistical data about user activities</returns>
    [HttpGet("statistics")]
    [SwaggerOperation(
        Summary = "Get activity statistics",
        Description = "Retrieves statistical data about user activities over a period of time",
        OperationId = "GetActivityStatistics")]
    [SwaggerResponse(StatusCodes.Status200OK, "Statistics retrieved successfully", typeof(object))]
    [SwaggerResponse(StatusCodes.Status401Unauthorized, "User is not authenticated")]
    public async Task<IActionResult> GetActivityStatistics(
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        // Get the authenticated user from the middleware context
        var authenticatedUser = HttpContext.Items["User"] as User;

        if (authenticatedUser == null)
            return Unauthorized(new { message = "User is not authenticated" });

        // Query the statistics
        var query = new GetActivityStatisticsQuery(authenticatedUser.Id, startDate, endDate);
        var statistics = await dashboardQueryService.Handle(query);

        return Ok(statistics);
    }

    /// <summary>
    ///     Log a user activity
    /// </summary>
    /// <param name="resource">The activity data to log</param>
    /// <returns>The created activity log</returns>
    [HttpPost("log-activity")]
    [SwaggerOperation(
        Summary = "Log user activity",
        Description = "Records a new user activity for tracking and analytics",
        OperationId = "LogUserActivity")]
    [SwaggerResponse(StatusCodes.Status201Created, "Activity logged successfully", typeof(ActivityLogResource))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "Invalid activity data")]
    [SwaggerResponse(StatusCodes.Status401Unauthorized, "User is not authenticated")]
    public async Task<IActionResult> LogUserActivity([FromBody] LogActivityResource resource)
    {
        // Get the authenticated user from the middleware context
        var authenticatedUser = HttpContext.Items["User"] as User;

        if (authenticatedUser == null)
            return Unauthorized(new { message = "User is not authenticated" });

        // Create the command
        var command = LogUserActivityCommandFromResourceAssembler.ToCommandFromResource(
            resource, authenticatedUser.Id);

        // Handle the command
        var activityLog = await dashboardCommandService.Handle(command);

        if (activityLog == null)
            return BadRequest(new { message = "Failed to log activity" });

        // Transform to resource
        var activityResource = ActivityLogResourceFromEntityAssembler.ToResourceFromEntity(activityLog);

        return CreatedAtAction(nameof(GetUserActivityLogs), new { limit = 1 }, activityResource);
    }
}
