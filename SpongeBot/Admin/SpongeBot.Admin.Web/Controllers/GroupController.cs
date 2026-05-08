using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Group;
using NgSoftware.SpongeBot.Admin.Web.Filters;
using NgSoftware.SpongeBot.Admin.Web.Models.Group;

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

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="GroupController"/>
    /// </summary>
    public GroupController(IGroupService groupService,
        IMapper mapper,
        IParserService parserService)
    {
        this.groupService = groupService;
        this.mapper = mapper;
        this.parserService = parserService;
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

        var gradeSheet = await groupService.GetGradeSheetByGroupIdAsync(groupId, cancellationToken);
        var gradeSheetViewModel = mapper.Map<GradeSheetViewModel>(gradeSheet);

        gradeSheetViewModel.ShowEditControls = true;
        var viewModel = new GroupDetailsViewModel
        {
            Group = groupViewModel,
            GradeSheet = gradeSheetViewModel
        };

        return View(viewModel);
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
    [ValidateModel<GroupModel>(nameof(Index))]
    public async Task<IActionResult> UpdateSettings(GroupViewModel model, int groupId, CancellationToken cancellationToken)
    {
        model.Id = groupId;

        var group = mapper.Map<GroupModel>(model);
        await groupService.UpdateAsync(group, cancellationToken);

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Добавление группы
    /// </summary>
    [HttpPost]
    [ValidateModel<GroupCreateModel>(nameof(Index))]
    public async Task<IActionResult> Create(GroupIndexViewModel model, CancellationToken cancellationToken)
    {
        var requestModel = mapper.Map<GroupCreateModel>(model.GroupCreateViewModel);
        if (model.GroupCreateViewModel.Learners != null)
        {
            requestModel.Learners = parserService.ParseLearners(model.GroupCreateViewModel.Learners);
        }

        await groupService.CreateAsync(requestModel, cancellationToken);

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Удаление группы
    /// </summary>
    [HttpPost("{id:int}/delete")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await groupService.DeleteAsync(id, cancellationToken);

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Просмотр ведомости группы по внешнему идентификатору (публичный доступ)
    /// </summary>
    [AllowAnonymous]
    [HttpGet("{externalGroupId:guid}/view")]
    public async Task<IActionResult> PublicView(Guid externalGroupId, CancellationToken cancellationToken)
    {
        var gradeSheet = await groupService.GetGradeSheetByExternalIdAsync(externalGroupId, cancellationToken);
        var gradeSheetViewModel = mapper.Map<GradeSheetViewModel>(gradeSheet);

        return View(nameof(View), gradeSheetViewModel);
    }
}

