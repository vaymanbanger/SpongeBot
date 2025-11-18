using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;

namespace NgSoftware.SpongeBot.Admin.Services.Contracts;

/// <summary>
/// Интерфейс сервиса для работы с парсингом
/// </summary>
public interface IParserService
{
    /// <summary>
    /// Парсит строку в <see cref="LearnerCreateModel"/>
    /// </summary>
    ICollection<LearnerCreateModel> ParseLearners(string input);
}
