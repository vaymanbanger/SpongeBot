using NgSoftware.SpongeBot.Context;

namespace NgSoftware.SpongeBot.Admin.Web.Infrastructures.Configuration;

public sealed partial class SpongeBotConfiguration : ISpongeBotContextConfiguration
{
    string ISpongeBotContextConfiguration.ConnectionString
        => configuration.GetConnectionString("SpongeBotConnection")!;
}
