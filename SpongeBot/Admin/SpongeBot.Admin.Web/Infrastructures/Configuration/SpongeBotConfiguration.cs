namespace NgSoftware.SpongeBot.Admin.Web.Infrastructures.Configuration;

/// <summary>
/// Конфигурирование проекта
/// </summary>
public sealed partial class SpongeBotConfiguration
{
    private readonly IConfiguration configuration;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="SpongeBotConfiguration"/>
    /// </summary>
    public SpongeBotConfiguration(IConfiguration configuration)
    {
        this.configuration = configuration;
    }
}
