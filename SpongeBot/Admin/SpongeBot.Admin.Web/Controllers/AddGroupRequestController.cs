using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.AddGroupRequest;
using NgSoftware.SpongeBot.Admin.Web.Models.AddGroupRequest;
using NgSoftware.SpongeBot.Admin.Web.Models.Group;

namespace NgSoftware.SpongeBot.Admin.Web.Controllers;

/// <summary>
/// Контроллер для работы с запросами на группу
/// </summary>
[Authorize]
public class AddGroupRequestController : Controller
{
    private readonly IMapper mapper;
    private readonly IAddGroupRequestService addGroupRequestService;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="AddGroupRequestController"/>
    /// </summary>
    public AddGroupRequestController(IAddGroupRequestService addGroupRequestService, IMapper mapper)
    {
        this.addGroupRequestService = addGroupRequestService;
        this.mapper = mapper;
    }

    /// <summary>
    /// Отображение запросов на группу
    /// </summary>
    [HttpGet("Group/Requests")]
    public async Task<IActionResult> Requests(AddGroupRequestModelFilter filter, CancellationToken cancellationToken)
    {
        var groups = await addGroupRequestService.GetAll(filter, cancellationToken);
        var groupIndex = new GroupIndexViewModel
        {
            AddGroupRequestTableViewModel = mapper.Map<IReadOnlyCollection<AddGroupRequestTableViewModel>>(groups)
        };

        return View("~/Views/Group/Index.cshtml", groupIndex);
    }

    /// <summary>
    /// Добавление запрос на группу
    /// </summary>
    [HttpPost("Group/Requests")]
    public Task<IActionResult> CreateGroupRequest(AddGroupRequestCreateViewModel model, CancellationToken cancellationToken)
    => throw new NotImplementedException();
}
