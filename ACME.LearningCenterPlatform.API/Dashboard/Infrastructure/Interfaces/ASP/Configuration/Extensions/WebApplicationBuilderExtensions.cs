using ACME.LearningCenterPlatform.API.Dashboard.Application.Internal.CommandServices;
using ACME.LearningCenterPlatform.API.Dashboard.Application.Internal.QueryServices;
using ACME.LearningCenterPlatform.API.Dashboard.Domain.Repositories;
using ACME.LearningCenterPlatform.API.Dashboard.Domain.Services;
using ACME.LearningCenterPlatform.API.Dashboard.Infrastructure.Persistence.EFC.Repositories;

namespace ACME.LearningCenterPlatform.API.Dashboard.Infrastructure.Interfaces.ASP.Configuration.Extensions;

/// <summary>
///     Web Application Builder Extensions for Dashboard Bounded Context
/// </summary>
/// <remarks>
///     This class contains extension methods to register the Dashboard bounded context services
///     in the dependency injection container.
/// </remarks>
public static class WebApplicationBuilderExtensions
{
    /// <summary>
    ///     Add Dashboard context services to the dependency injection container
    /// </summary>
    /// <param name="builder">The web application builder instance</param>
    public static void AddDashboardContextServices(this WebApplicationBuilder builder)
    {
        // Dashboard Bounded Context Injection Configuration

        // Repositories
        builder.Services.AddScoped<IUserActivityLogRepository, UserActivityLogRepository>();

        // Services (CQRS)
        builder.Services.AddScoped<IDashboardCommandService, DashboardCommandService>();
        builder.Services.AddScoped<IDashboardQueryService, DashboardQueryService>();
    }
}
