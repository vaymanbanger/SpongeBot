using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Web.Models;

namespace NgSoftware.SpongeBot.Admin.Web.Controllers;

/// <summary>
/// Контроллер для работы с группами
/// </summary>
[Authorize]
public class GroupController : Controller
{
    private readonly IGroupService  groupService;
    private readonly IMapper mapper;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="GroupController"/>
    /// </summary>
    public GroupController(IGroupService groupService, IMapper mapper)
    {
        this.groupService = groupService;
        this.mapper = mapper;
    }

    /// <summary>
    /// Отображение формы групп
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var groups = await groupService.GetAllActiveAsync(cancellationToken);

        return View(mapper.Map<IReadOnlyCollection<GroupViewModel>>(groups));
    }
}

