using NgSoftware.SpongeBot.Common.Core.Contracts.Pagination;

namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;

/// <summary>
/// Запрос страницы студентов
/// </summary>
public record LearnersPagedRequest(int PageNumber, int PageSize, int GroupId, LearnerFilter Filter)
    : PagedCollectionRequest<LearnerFilter>(PageNumber, PageSize, Filter);
