namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;

/// <summary>
/// Фильтр моделей студентов
/// </summary>
/// <param name="WithDeleted">Включать ли удаленных в выборку</param>
public record LearnerModelFilter(bool WithDeleted = true);
