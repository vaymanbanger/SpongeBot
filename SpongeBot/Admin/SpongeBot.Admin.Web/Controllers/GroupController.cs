using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.AddGroupRequest;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Group;
using NgSoftware.SpongeBot.Admin.Web.Models.AddGroupRequest;
using NgSoftware.SpongeBot.Admin.Web.Models.Group;
using NgSoftware.SpongeBot.Common.Core.Contracts;

namespace NgSoftware.SpongeBot.Admin.Web.Controllers;

/// <summary>
/// Контроллер для работы с группами
/// </summary>
[Authorize]
public class GroupController : Controller
{
    private readonly IGroupService groupService;
    private readonly IMapper mapper;
    private readonly IParserService parserService;
    private readonly IValidateService validateService;
    private readonly IAddGroupRequestService addGroupRequestService;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="GroupController"/>
    /// </summary>
    public GroupController(IGroupService groupService, IMapper mapper, IParserService parserService,
        IValidateService validateService,
        IAddGroupRequestService addGroupRequestService)
    {
        this.groupService = groupService;
        this.mapper = mapper;
        this.parserService = parserService;
        this.validateService = validateService;
        this.addGroupRequestService = addGroupRequestService;
    }

    /// <summary>
    /// Отображение формы активных групп
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var groups = await groupService.GetAllActiveAsync(cancellationToken);
        var groupIndex = new GroupIndexViewModel
        {
            GroupCreateViewModel = new GroupCreateViewModel(),
            GroupViewModels = mapper.Map<IReadOnlyCollection<GroupViewModel>>(groups)
        };

        return View(groupIndex);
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

        return View("Index", groupIndex);
    }

    /// <summary>
    /// Отображение формы архивных групп
    /// </summary>
    [HttpGet("Group/Archive")]
    public async Task<IActionResult> Archive(CancellationToken cancellationToken)
    {
        var groups = await groupService.GetAllArchiveAsync(cancellationToken);
        var groupIndex = new GroupIndexViewModel
        {
            GroupCreateViewModel = new GroupCreateViewModel(),
            GroupViewModels = mapper.Map<IReadOnlyCollection<GroupViewModel>>(groups)
        };

        return View("Index", groupIndex);
    }

    /// <summary>
    /// Отображение формы архивных групп
    /// </summary>
    [HttpPost("Group/Archive")]
    public async Task<IActionResult> Archive(int id, CancellationToken cancellationToken)
    {
        await groupService.RestoreArchiveAsync(id, cancellationToken);

        return RedirectToAction("Archive");
    }

    /// <summary>
    /// Просмотр группы
    /// </summary>
    [HttpGet("Group/{groupId:int}")]
    public async Task<IActionResult> Details(int groupId, CancellationToken cancellationToken)
    {
        var group = await groupService.GetArchiveByIdAsync(groupId, cancellationToken);
        var groupViewModel = mapper.Map<GroupViewModel>(group);

        return View(groupViewModel);
    }

    /// <summary>
    /// Добавление группы
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create(GroupIndexViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View("Index", model);
        }

        var requestModel = mapper.Map<GroupCreateModel>(model.GroupCreateViewModel);
        if (model.GroupCreateViewModel.Learners != null)
        {
            requestModel.Learners = parserService.ParseLearners(model.GroupCreateViewModel.Learners);
        }

        await validateService.ValidateAsync(requestModel, cancellationToken);
        await groupService.CreateAsync(requestModel, cancellationToken);

        return RedirectToAction("Index");
    }
}

