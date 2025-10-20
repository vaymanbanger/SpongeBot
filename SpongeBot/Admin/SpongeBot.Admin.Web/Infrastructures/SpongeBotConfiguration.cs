using NgSoftware.SpongeBot.Context;

namespace NgSoftware.SpongeBot.Admin.Web.Infrastructures;

public sealed partial class SpongeBotConfiguration : ISpongeBotContextConfiguration
{
    string ISpongeBotContextConfiguration.ConnectionString
        => configuration.GetConnectionString("SpongeBotConnection")!;
}
