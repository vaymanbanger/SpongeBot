using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NgSoftware.SpongeBot.Context.Entities.Contracts;
using NgSoftware.SpongeBot.Context.EntityFrameworkCore;

namespace NgSoftware.SpongeBot.Admin.Entities.Configurations;

/// <summary>
/// Конфигурация <see cref="Learner"/>
/// </summary>
public class LearnerConfiguration : IEntityTypeConfiguration<Learner>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Learner> builder)
    {
        builder.ToTable("Learners");
        builder.HasIdAsKey();

        builder.Property(e => e.FirstName)
               .IsRequired()
               .HasMaxLength(EntityConstants.ShortLength);

        builder.Property(e => e.LastName)
               .IsRequired()
               .HasMaxLength(EntityConstants.ShortLength);

        builder.Property(e => e.Patronymic)
               .HasMaxLength(EntityConstants.ShortLength);

        builder.HasOne(d => d.Group)
               .WithMany(p => p.Learners)
               .HasForeignKey(d => d.GroupId)
               .OnDelete(DeleteBehavior.NoAction);
    }
}
