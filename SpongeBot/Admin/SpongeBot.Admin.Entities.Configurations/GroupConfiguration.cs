using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NgSoftware.SpongeBot.Context.Entities.Contracts;
using NgSoftware.SpongeBot.Context.EntityFrameworkCore;

namespace NgSoftware.SpongeBot.Admin.Entities.Configurations;

/// <summary>
/// Конфигурация <see cref="Group"/>
/// </summary>
public class GroupConfiguration : IEntityTypeConfiguration<Group>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Group> builder)
    {
        builder.ToTable("Groups");
        builder.HasIdAsKey();

        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(EntityConstants.ShortLength);

        builder.Property(e => e.Description)
            .IsRequired()
            .HasMaxLength(EntityConstants.LongLength);

        builder.Property(e => e.TelegramChatId)
            .IsRequired();

        builder.Property(e => e.ExternalId)
            .IsRequired();

        builder.HasIndex(e => e.ExternalId)
            .IsUnique()
            .HasDatabaseName($"IX_{nameof(Group)}_{nameof(Group.ExternalId)}");
    }
}
