using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NgSoftware.SpongeBot.Context.Entities.Contracts;
using NgSoftware.SpongeBot.Context.EntityFrameworkCore;

namespace NgSoftware.SpongeBot.Admin.Entities.Configurations;

/// <summary>
/// Конфигурация <see cref="Assignment"/>
/// </summary>
public class AssignmentConfiguration : IEntityTypeConfiguration<Assignment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Assignment> builder)
    {
        builder.ToTable("Assignments");
        builder.HasIdAsKey();

        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(EntityConstants.MediumLength);
        builder.HasIndex(e => e.Name)
            .IsUnique()
            .HasDatabaseName($"IX_{nameof(Assignment)}_{nameof(Assignment.Name)}");

        builder.Property(e => e.Description)
            .IsRequired()
            .HasMaxLength(EntityConstants.LongLength);

        builder.Property(e => e.Picture)
            .HasColumnType("bytea");

        builder.Property(e => e.WorkDays)
            .IsRequired();

        builder.Property(e => e.TelegramPresenter)
            .IsRequired()
            .HasMaxLength(EntityConstants.LongLength);

        builder.Property(e => e.Checklist)
            .IsRequired()
            .HasMaxLength(EntityConstants.LongLength);

        builder.Property(e => e.Icon)
            .HasMaxLength(EntityConstants.IconLength);

        builder.Property(e => e.VerifierIds)
            .HasConversion(
                list => list.Count == 0 ? string.Empty : string.Join(";", list),
                str => string.IsNullOrWhiteSpace(str)
                    ? new List<Guid>()
                    : str.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .Select(ToGuid)
                        .Where(g => g != Guid.Empty)
                        .ToList()
            )
            .IsRequired()
            .HasMaxLength(EntityConstants.LongLength);
    }

    private static Guid ToGuid(string input)
    {
        return Guid.TryParse(input, out var guid) ? guid : Guid.Empty;
    }
}
