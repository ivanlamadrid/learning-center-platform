using ACME.LearningCenterPlatform.API.Dashboard.Domain.Model.Aggregates;
using ACME.LearningCenterPlatform.API.Dashboard.Domain.Model.ValueObjects;
using EntityFrameworkCore.CreatedUpdatedDate.Extensions;
using Microsoft.EntityFrameworkCore;

namespace ACME.LearningCenterPlatform.API.Dashboard.Infrastructure.Persistence.EFC.Configuration.Extensions;

/// <summary>
///     Model Builder Extensions for Dashboard Bounded Context
/// </summary>
/// <remarks>
///     This class contains extension methods to configure the Entity Framework model
///     for the Dashboard bounded context entities.
/// </remarks>
public static class ModelBuilderExtensions
{
    /// <summary>
    ///     Configure the Dashboard bounded context model
    /// </summary>
    /// <param name="builder">The model builder instance</param>
    public static void ConfigureDashboardContext(this ModelBuilder builder)
    {
        // Configure UserActivityLog entity
        builder.Entity<UserActivityLog>(entity =>
        {
            // Table name
            entity.ToTable("UserActivityLogs");

            // Primary key
            entity.HasKey(e => e.Id);

            // Properties
            entity.Property(e => e.Id)
                .IsRequired()
                .ValueGeneratedOnAdd();

            entity.Property(e => e.UserId)
                .IsRequired();

            entity.Property(e => e.Description)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(e => e.Timestamp)
                .IsRequired();

            // Configure ActivityType as owned entity (Value Object)
            entity.OwnsOne(e => e.ActivityType, activityType =>
            {
                activityType.Property(at => at.Type)
                    .HasColumnName("ActivityType")
                    .IsRequired()
                    .HasMaxLength(50);
            });

            // Add audit fields (CreatedAt, UpdatedAt)
            entity.HasCreatedUpdatedDate();

            // Indexes for better query performance
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.Timestamp);
            entity.HasIndex(e => new { e.UserId, e.Timestamp });
        });
    }
}
