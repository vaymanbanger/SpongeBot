using NgSoftware.SpongeBot.Common.Core.Contracts.Pagination;

namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;

/// <summary>
/// Запрос страницы из списка студентов
/// </summary>
public record LearnersPagedRequestModel(int PageNumber, int PageSize, int GroupId, LearnerModelFilter Filter)
    : PagedCollectionRequest<LearnerModelFilter>(PageNumber, PageSize, Filter);
