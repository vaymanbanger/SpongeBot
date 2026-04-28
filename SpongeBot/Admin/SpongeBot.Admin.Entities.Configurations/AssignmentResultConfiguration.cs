using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NgSoftware.SpongeBot.Context.EntityFrameworkCore;

namespace NgSoftware.SpongeBot.Admin.Entities.Configurations;

/// <summary>
/// Конфигурация <see cref="AssignmentResult"/>
/// </summary>
public class AssignmentResultConfiguration : IEntityTypeConfiguration<AssignmentResult>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssignmentResult> builder)
    {
        builder.ToTable("AssignmentResults");
        builder.HasIdAsKey();

        builder.Property(e => e.Rate);

        builder.Property(e => e.VerificationState).HasMaxLength(50);
        builder.Property(e => e.VerificationStartTime);
        builder.Property(e => e.VerificationEndTime);

        builder.HasOne(e => e.Learner)
            .WithMany(e => e.AssignmentResults)
            .HasForeignKey(e => e.LearnerId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(e => e.GroupAssignment)
            .WithMany(e => e.Results)
            .HasForeignKey(e => e.GroupAssignmentId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
