using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NgSoftware.SpongeBot.Context.EntityFrameworkCore;

namespace NgSoftware.SpongeBot.Admin.Entities.Configurations;

/// <summary>
/// Конфигурация <see cref="GroupAssignment"/>
/// </summary>
public class GroupAssignmentConfiguration : IEntityTypeConfiguration<GroupAssignment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GroupAssignment> builder)
    {
        builder.ToTable("GroupAssignments");
        builder.HasIdAsKey();

        builder.Property(e => e.Color)
            .IsRequired()
            .HasMaxLength(7);

        builder.Property(e => e.StartDate)
            .IsRequired();

        builder.Property(e => e.EndDate)
            .IsRequired();

        builder.HasOne(e => e.Group)
            .WithMany(e => e.GroupAssignments)
            .HasForeignKey(e => e.GroupId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(e => e.Assignment)
            .WithMany(e => e.GroupAssignments)
            .HasForeignKey(e => e.AssignmentId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasIndex(e => new { e.GroupId, e.AssignmentId })
            .IsUnique()
            .HasDatabaseName($"IX_{nameof(GroupAssignment)}_{nameof(GroupAssignment.GroupId)}_{nameof(GroupAssignment.AssignmentId)}");
    }
}
