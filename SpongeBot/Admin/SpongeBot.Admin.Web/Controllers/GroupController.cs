using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Group;
using NgSoftware.SpongeBot.Admin.Web.Models.Group;
using NgSoftware.SpongeBot.Common.Core.Contracts;
using NgSoftware.SpongeBot.Common.Mvc.Extensions;

namespace NgSoftware.SpongeBot.Admin.Web.Controllers;

/// <summary>
/// Контроллер для работы с группами
/// </summary>
[Authorize]
[Route("group")]
public class GroupController : Controller
{
    private readonly IGroupService groupService;
    private readonly IMapper mapper;
    private readonly IParserService parserService;
    private readonly IValidateService validateService;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="GroupController"/>
    /// </summary>
    public GroupController(IGroupService groupService, IMapper mapper, IParserService parserService,
        IValidateService validateService)
    {
        this.groupService = groupService;
        this.mapper = mapper;
        this.parserService = parserService;
        this.validateService = validateService;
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
    /// Удаление активной группы
    /// </summary>
    [HttpPost("delete")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await groupService.DeleteAsync(id, cancellationToken);

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Отображение формы архивных групп
    /// </summary>
    [HttpGet("archive")]
    public async Task<IActionResult> Archive(CancellationToken cancellationToken)
    {
        var groups = await groupService.GetAllArchiveAsync(cancellationToken);
        var groupIndex = new GroupIndexViewModel
        {
            GroupCreateViewModel = new GroupCreateViewModel(),
            GroupViewModels = mapper.Map<IReadOnlyCollection<GroupViewModel>>(groups)
        };

        return View(nameof(Index), groupIndex);
    }

    /// <summary>
    /// Восстановление архивной группы
    /// </summary>
    [HttpPost("archive")]
    public async Task<IActionResult> RestoreArchive(int id, CancellationToken cancellationToken)
    {
        await groupService.RestoreArchiveAsync(id, cancellationToken);

        return RedirectToAction(nameof(Archive));
    }

    /// <summary>
    /// Просмотр группы
    /// </summary>
    [HttpGet("{groupId:int}")]
    public async Task<IActionResult> Details(int groupId, CancellationToken cancellationToken)
    {
        var group = await groupService.GetWithArchiveByIdAsync(groupId, cancellationToken);
        var groupViewModel = mapper.Map<GroupViewModel>(group);

        return View(groupViewModel);
    }

    /// <summary>
    /// Форма настроек группы
    /// </summary>
    [HttpGet("{groupId:int}/settings")]
    public async Task<IActionResult> Settings(int groupId, CancellationToken cancellationToken)
    {
        var group = await groupService.GetWithArchiveByIdAsync(groupId, cancellationToken);
        var groupViewModel = mapper.Map<GroupViewModel>(group);

        return View(groupViewModel);
    }

    /// <summary>
    /// Редактирование группы
    /// </summary>
    [HttpPost("{groupId:int}/settings")]
    public async Task<IActionResult> UpdateSettings(GroupViewModel model, int groupId, CancellationToken cancellationToken)
    {
        model.Id = groupId;
        if (!ModelState.IsValid)
        {
            return View(nameof(Settings), model);
        }

        var group = mapper.Map<GroupModel>(model);
        var validationResult = await validateService.ValidateAsync(group, cancellationToken);
        if (!validationResult.IsValid)
        {
            ModelState.AddServerErrors(validationResult.Errors);
            return View(nameof(Index));
        }
        await groupService.UpdateAsync(group, cancellationToken);

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Добавление группы
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create(GroupIndexViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(nameof(Index), model);
        }

        var requestModel = mapper.Map<GroupCreateModel>(model.GroupCreateViewModel);
        if (model.GroupCreateViewModel.Learners != null)
        {
            requestModel.Learners = parserService.ParseLearners(model.GroupCreateViewModel.Learners);
        }

        var validationResult = await validateService.ValidateAsync(requestModel, cancellationToken);
        if (!validationResult.IsValid)
        {
            ModelState.AddServerErrors(validationResult.Errors);
            return View(nameof(Details));
        }
        await groupService.CreateAsync(requestModel, cancellationToken);

        return RedirectToAction(nameof(Index));
    }
}

