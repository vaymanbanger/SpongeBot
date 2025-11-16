namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;

/// <summary>
/// Фильтр студентов
/// </summary>
/// <param name="WithDeleted">Включать ли удаленных студентов в выборку</param>
public record LearnerFilter(bool WithDeleted = true);
