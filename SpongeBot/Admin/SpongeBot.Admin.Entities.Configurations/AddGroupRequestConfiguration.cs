using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NgSoftware.SpongeBot.Context.Entities.Contracts;
using NgSoftware.SpongeBot.Context.EntityFrameworkCore;

namespace NgSoftware.SpongeBot.Admin.Entities.Configurations;

/// <summary>
/// Конфигурация для <see cref="AddGroupRequest"/>
/// </summary>
public class AddGroupRequestConfiguration : IEntityTypeConfiguration<AddGroupRequest>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<AddGroupRequest> builder)
    {
        builder.ToTable("AddGroupRequests");
        builder.HasIdAsKey();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(EntityConstants.ShortLength);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(EntityConstants.LongLength);

        builder.Property(x => x.Learners)
            .IsRequired()
            .HasMaxLength(EntityConstants.LongLength);

        builder.Property(x => x.TelegramChatId)
            .IsRequired();
        builder.HasIndex(x => x.Name)
            .IsUnique()
            .HasDatabaseName($"IX_{nameof(AddGroupRequest)}_{nameof(AddGroupRequest.Name)}");
    }
}
