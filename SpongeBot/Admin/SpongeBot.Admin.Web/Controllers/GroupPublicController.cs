using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Web.Models.Group;

namespace NgSoftware.SpongeBot.Admin.Web.Controllers;

/// <summary>
/// Контроллер для публичного просмотра группы
/// </summary>
[Route("group")]
public class GroupPublicController : Controller
{
    private readonly IGroupService groupService;
    private readonly IMapper mapper;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="GroupPublicController"/>
    /// </summary>
    public GroupPublicController(IGroupService groupService, IMapper mapper)
    {
        this.groupService = groupService;
        this.mapper = mapper;
    }

    /// <summary>
    /// Просмотр ведомости группы по внешнему идентификатору
    /// </summary>
    [HttpGet("{externalGroupId:guid}/view")]
    public async Task<IActionResult> View(Guid externalGroupId, CancellationToken cancellationToken)
    {
        var gradeSheet = await groupService.GetGradeSheetByExternalIdAsync(externalGroupId, cancellationToken);
        var gradeSheetViewModel = mapper.Map<GradeSheetViewModel>(gradeSheet);

        return View(gradeSheetViewModel);
    }
}