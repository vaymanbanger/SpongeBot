using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment;
using NgSoftware.SpongeBot.Admin.Web.Filters;
using NgSoftware.SpongeBot.Admin.Web.Models.GroupAssignment;
using NgSoftware.SpongeBot.Admin.Web.Models.Verifier;
using NgSoftware.SpongeBot.Admin.Verifiers.Contracts;
using NgSoftware.SpongeBot.Common.Core.Contracts;
using NgSoftware.SpongeBot.Common.Mvc.Extensions;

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

        var availableAssignments = await groupAssignmentService.GetAvailableAssignmentsAsync(groupId, cancellationToken);
        var groupAssignments = await groupAssignmentService.GetGroupAssignmentsAsync(groupId, cancellationToken);

        var model = new GroupAssignmentAddFormViewModel
        {
            GroupId = groupId,
            GroupName = group.Name,
            AvailableAssignments = mapper.Map<IReadOnlyCollection<AvailableAssignmentViewModel>>(availableAssignments),
            GroupAssignments = groupAssignments.Select(x => new GroupAssignmentViewModel { Id = x.Id, Name = x.Name, Order = x.Order }).ToList(),
            CreateModel = new GroupAssignmentCreateViewModel { GroupId = groupId },
            AvailableVerifiers = verifiers.Select(v => new VerifierViewModel { Id = v.Id, Icon = v.Icon, Name = v.Name }).ToList()
        };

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
            var group = await groupService.GetWithArchiveByIdAsync(groupId, cancellationToken);
            if (group is null)
            {
                return NotFound();
            }

            var availableAssignments = await groupAssignmentService.GetAvailableAssignmentsAsync(groupId, cancellationToken);
            var groupAssignments = await groupAssignmentService.GetGroupAssignmentsAsync(groupId, cancellationToken);

            var viewModel = new GroupAssignmentAddFormViewModel
            {
                GroupId = groupId,
                GroupName = group.Name,
                AvailableAssignments = mapper.Map<IReadOnlyCollection<AvailableAssignmentViewModel>>(availableAssignments),
                GroupAssignments = groupAssignments.Select(x => new GroupAssignmentViewModel { Id = x.Id, Name = x.Name, Order = x.Order }).ToList(),
                CreateModel = formModel.CreateModel,
                SelectedExistingAssignmentId = formModel.SelectedExistingAssignmentId,
                InsertPosition = formModel.InsertPosition,
                AvailableVerifiers = verifiers.Select(v => new VerifierViewModel { Id = v.Id, Icon = v.Icon, Name = v.Name }).ToList()
            };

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

        var groupAssignments = await groupAssignmentService.GetGroupAssignmentsAsync(groupId, cancellationToken);

        var model = new GroupAssignmentEditFormViewModel
        {
            GroupId = groupId,
            GroupAssignmentId = groupAssignmentId,
            GroupAssignments = groupAssignments.Select(x => new GroupAssignmentViewModel { Id = x.Id, Name = x.Name }).ToList(),
            EditModel = mapper.Map<GroupAssignmentEditViewModel>(groupAssignment)
        };
        model.EditModel.Id = groupAssignmentId;

        return View(model);
    }

    /// <summary>
    /// Редактирование задания группы
    /// </summary>
    [HttpPost("{groupAssignmentId:int}/edit")]
    [ValidateModel<GroupAssignmentEditModel>(nameof(Edit))]
    public async Task<IActionResult> Edit(int groupId, int groupAssignmentId, GroupAssignmentEditFormViewModel formModel, CancellationToken cancellationToken)
    {
        formModel.EditModel.Id = groupAssignmentId;
        var serviceModel = mapper.Map<GroupAssignmentEditModel>(formModel.EditModel);
        await groupAssignmentService.EditGroupAssignment(serviceModel, cancellationToken);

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
}
