using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment;
using NgSoftware.SpongeBot.Admin.Web.Models.GroupAssignment;
using NgSoftware.SpongeBot.Admin.Web.Models.Verifier;
using NgSoftware.SpongeBot.Admin.Verifiers.Contracts;
using NgSoftware.SpongeBot.Common.Core.Contracts;
using NgSoftware.SpongeBot.Common.Mvc.Extensions;
using NgSoftware.SpongeBot.Admin.Web.Filters;

namespace NgSoftware.SpongeBot.Admin.Web.Controllers;

/// <summary>
/// Контроллер для управления заданиями группы
/// </summary>
[Authorize]
[Route("group/{groupId:int}/assignment")]
public class GroupAssignmentController : Controller
{
    private readonly IGroupAssignmentService groupAssignmentService;
    private readonly IMapper mapper;
    private readonly IGroupService groupService;
    private readonly IEnumerable<IVerifier> verifiers;
    private readonly IValidateService validateService;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="GroupAssignmentController"/>
    /// </summary>
    public GroupAssignmentController(
        IGroupAssignmentService groupAssignmentService,
        IMapper mapper,
        IGroupService groupService,
        IEnumerable<IVerifier> verifiers,
        IValidateService validateService)
    {
        this.groupAssignmentService = groupAssignmentService;
        this.mapper = mapper;
        this.groupService = groupService;
        this.verifiers = verifiers;
        this.validateService = validateService;
    }

    /// <summary>
    /// Форма добавления задания в группу
    /// </summary>
    [HttpGet("add")]
    public async Task<IActionResult> Add(int groupId, CancellationToken cancellationToken)
    {
        var group = await groupService.GetWithArchiveByIdAsync(groupId, cancellationToken);
        if (group is null)
        {
            return NotFound();
        }

        var model = await BuildAddFormViewModel(groupId, cancellationToken: cancellationToken);
        return View(model);
    }

    /// <summary>
    /// Добавление задания в группу
    /// </summary>
    [HttpPost("add")]
    public async Task<IActionResult> Add(GroupAssignmentAddFormViewModel formModel,
        [FromRoute(Name = "groupId")] int groupId,
        CancellationToken cancellationToken)
    {
        var validationModel = mapper.Map<GroupAssignmentCreateModel>(formModel.CreateModel);
        var validationResult = await validateService.ValidateAsync(validationModel, cancellationToken);
        if (!validationResult.IsValid)
        {
            var viewModel = await BuildAddFormViewModel(
                groupId,
                formModel.CreateModel,
                formModel.SelectedExistingAssignmentId,
                formModel.InsertPosition,
                cancellationToken);

            ModelState.AddServerErrors(validationResult.Errors);
            return View("Add", viewModel);
        }

        var currentAssignments = await groupAssignmentService.GetGroupAssignmentsAsync(groupId, cancellationToken);

        var leftOrder = 0;
        if (formModel.SelectedExistingAssignmentId.HasValue)
        {
            var leftAssignment = currentAssignments
                .FirstOrDefault(x => x.Id == formModel.SelectedExistingAssignmentId.Value);
            if (leftAssignment != null)
            {
                leftOrder = leftAssignment.Order;
            }
        }

        formModel.CreateModel.Order = leftOrder;
        var model = mapper.Map<GroupAssignmentCreateModel>(formModel.CreateModel);
        await groupAssignmentService.AddGroupAssignment(model, cancellationToken);

        return RedirectToAction("Details", "Group", new { groupId });
    }

    /// <summary>
    /// Форма редактирования задания группы
    /// </summary>
    [HttpGet("{groupAssignmentId:int}/edit")]
    public async Task<IActionResult> Edit(int groupId, int groupAssignmentId, CancellationToken cancellationToken)
    {
        var groupAssignment = await groupAssignmentService.GetGroupAssignmentByIdAsync(groupAssignmentId, cancellationToken);
        if (groupAssignment is null)
        {
            return NotFound();
        }

        var group = await groupService.GetWithArchiveByIdAsync(groupId, cancellationToken);
        if (group is null)
        {
            return NotFound();
        }

        var model = await BuildEditFormViewModel(groupId, groupAssignmentId, cancellationToken: cancellationToken);
        return View(model);
    }

    /// <summary>
    /// Редактирование задания группы
    /// </summary>
    [HttpPost("{groupAssignmentId:int}/edit")]
    [ValidateModel<GroupAssignmentEditModel>(nameof(Edit))]
    public async Task<IActionResult> Edit(int groupId,
        int groupAssignmentId,
        GroupAssignmentEditFormViewModel formModel,
        CancellationToken cancellationToken)
    {
        formModel.EditModel.Id = groupAssignmentId;

        if (!ModelState.IsValid)
        {
            var viewModel = await BuildEditFormViewModel(
                groupId,
                groupAssignmentId,
                formModel.EditModel,
                cancellationToken);

            return View("Edit", viewModel);
        }

        var serviceModel = mapper.Map<GroupAssignmentEditModel>(formModel.EditModel);
        await groupAssignmentService.EditGroupAssignment(serviceModel, cancellationToken);

        if (formModel.SelectedExistingAssignmentId.HasValue)
        {
            var selectedAssignment = await groupAssignmentService.GetGroupAssignmentByIdAsync(
                formModel.SelectedExistingAssignmentId.Value, cancellationToken);

            if (selectedAssignment != null)
            {
                var moveModel = new GroupAssignmentMoveModel
                {
                    Id = groupAssignmentId,
                    NewOrder = selectedAssignment.Order
                };
                await groupAssignmentService.MoveAssignment(moveModel, cancellationToken);
            }
        }

        return RedirectToAction("Details", "Group", new { groupId });
    }

    /// <summary>
    /// Перемещение задания по ведомости
    /// </summary>
    [HttpPost("{groupAssignmentId:int}/move")]
    public async Task<IActionResult> Move(int groupId, int groupAssignmentId, GroupAssignmentMoveViewModel model, CancellationToken cancellationToken)
    {
        var serviceModel = mapper.Map<GroupAssignmentMoveModel>(model);
        serviceModel.Id = groupAssignmentId;
        await groupAssignmentService.MoveAssignment(serviceModel, cancellationToken);

        return RedirectToAction("Details", "Group", new { groupId });
    }

    /// <summary>
    /// Удаление задания группы
    /// </summary>
    [HttpPost("{groupAssignmentId:int}/delete")]
    public async Task<IActionResult> Delete(int groupId, int groupAssignmentId, CancellationToken cancellationToken)
    {
        await groupAssignmentService.DeleteGroupAssignment(groupAssignmentId, cancellationToken);

        return RedirectToAction("Details", "Group", new { groupId });
    }

    /// <summary>
    /// Отмена задания в группе
    /// </summary>
    [HttpPost("{groupAssignmentId:int}/stop")]
    public async Task<IActionResult> Stop(int groupId, int groupAssignmentId, CancellationToken cancellationToken)
    {
        await groupAssignmentService.StopAssignmentAsync(groupAssignmentId, cancellationToken);

        return RedirectToAction("Details", "Group", new { groupId });
    }

    /// <summary>
    /// Форма запуска задания в группе
    /// </summary>
    [HttpGet("start")]
    public async Task<IActionResult> Start(int groupId, int? groupAssignmentId, CancellationToken cancellationToken)
    {
        var group = await groupService.GetWithArchiveByIdAsync(groupId, cancellationToken);
        if (group is null)
        {
            return NotFound();
        }

        var model = await BuildStartFormViewModel(groupId, selectedGroupAssignmentId: groupAssignmentId, cancellationToken: cancellationToken);
        return View(model);
    }

    /// <summary>
    /// Запуск задания в группе
    /// </summary>
    [HttpPost("start")]
    public async Task<IActionResult> Start(StartAssignmentFormViewModel formModel,
        [FromRoute(Name = "groupId")] int groupId,
        CancellationToken cancellationToken)
    {
        var validationModel = mapper.Map<GroupAssignmentStartModel>(formModel.StartModel);
        var validationResult = await validateService.ValidateAsync(validationModel, cancellationToken);
        if (!validationResult.IsValid)
        {
            var viewModel = await BuildStartFormViewModel(
                groupId,
                formModel.StartModel,
                selectedGroupAssignmentId: formModel.SelectedGroupAssignmentId,
                cancellationToken: cancellationToken);

            ModelState.AddServerErrors(validationResult.Errors);
            return View("Start", viewModel);
        }

        await groupAssignmentService.StartAssignmentAsync(validationModel, cancellationToken);

        return RedirectToAction("Details", "Group", new { groupId });
    }

    private List<VerifierViewModel> GetAvailableVerifiers()
        => verifiers.Select(v => new VerifierViewModel { Id = v.Id, Icon = v.Icon, Name = v.Name }).ToList();

    private async Task<GroupAssignmentAddFormViewModel> BuildAddFormViewModel(
        int groupId,
        GroupAssignmentCreateViewModel? createModel = null,
        int? selectedExistingAssignmentId = null,
        InsertPosition insertPosition = InsertPosition.After,
        CancellationToken cancellationToken = default)
    {
        var group = await groupService.GetWithArchiveByIdAsync(groupId, cancellationToken);
        var availableAssignments = await groupAssignmentService.GetAvailableAssignmentsAsync(groupId, cancellationToken);
        var groupAssignments = await groupAssignmentService.GetGroupAssignmentsAsync(groupId, cancellationToken);

        return new GroupAssignmentAddFormViewModel
        {
            GroupId = groupId,
            GroupName = group.Name,
            AvailableAssignments = mapper.Map<IReadOnlyCollection<AvailableAssignmentViewModel>>(availableAssignments),
            GroupAssignments = groupAssignments.Select(x
                => new GroupAssignmentViewModel { Id = x.Id, Name = x.Name, Order = x.Order }).ToList(),
            CreateModel = createModel ?? new GroupAssignmentCreateViewModel { GroupId = groupId },
            AvailableVerifiers = GetAvailableVerifiers(),
            SelectedExistingAssignmentId = selectedExistingAssignmentId,
            InsertPosition = insertPosition
        };
    }

    private async Task<GroupAssignmentEditFormViewModel> BuildEditFormViewModel(
        int groupId,
        int groupAssignmentId,
        GroupAssignmentEditViewModel? editModel = null,
        CancellationToken cancellationToken = default)
    {
        var group = await groupService.GetWithArchiveByIdAsync(groupId, cancellationToken);
        var groupAssignment = await groupAssignmentService.GetGroupAssignmentByIdAsync(groupAssignmentId, cancellationToken);
        var groupAssignments = await groupAssignmentService.GetGroupAssignmentsAsync(groupId, cancellationToken);

        return new GroupAssignmentEditFormViewModel
        {
            GroupId = groupId,
            GroupName = group.Name,
            GroupAssignmentId = groupAssignmentId,
            AssignmentName = groupAssignment?.AssignmentName ?? string.Empty,
            GroupAssignments = groupAssignments.Select(x =>
                new GroupAssignmentViewModel { Id = x.Id, Name = x.Name, Order = x.Order }).ToList(),
            EditModel = editModel ?? mapper.Map<GroupAssignmentEditViewModel>(groupAssignment)
        };
    }

    private async Task<StartAssignmentFormViewModel> BuildStartFormViewModel(
        int groupId,
        GroupAssignmentStartViewModel? startModel = null,
        int? selectedGroupAssignmentId = null,
        CancellationToken cancellationToken = default)
    {
        var group = await groupService.GetWithArchiveByIdAsync(groupId, cancellationToken);
        var notStartedAssignments = await groupAssignmentService.GetNotStartedGroupAssignmentsAsync(groupId, cancellationToken);

        return new StartAssignmentFormViewModel
        {
            GroupId = groupId,
            GroupName = group.Name,
            AvailableAssignments = mapper.Map<IReadOnlyCollection<AvailableAssignmentViewModel>>(notStartedAssignments),
            AvailableVerifiers = GetAvailableVerifiers(),
            StartModel = startModel ?? new GroupAssignmentStartViewModel
            {
                StartDate = DateTimeOffset.Now,
                GroupAssignmentId = selectedGroupAssignmentId ?? 0,
            },
            SelectedGroupAssignmentId = selectedGroupAssignmentId,
        };
    }
}
