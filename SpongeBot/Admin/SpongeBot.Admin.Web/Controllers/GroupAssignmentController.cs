using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment;
using NgSoftware.SpongeBot.Admin.Web.Filters;
using NgSoftware.SpongeBot.Admin.Web.Models.GroupAssignment;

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

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="GroupAssignmentController"/>
    /// </summary>
    public GroupAssignmentController(
        IGroupAssignmentService groupAssignmentService,
        IMapper mapper,
        IGroupService groupService)
    {
        this.groupAssignmentService = groupAssignmentService;
        this.mapper = mapper;
        this.groupService = groupService;
    }

    /// <summary>
    /// Форма добавления задания в группу
    /// </summary>
    [HttpGet("add")]
    public async Task<IActionResult> Add(int groupId, CancellationToken cancellationToken)
    {
        var group = await groupService.GetWithArchiveByIdAsync(groupId, cancellationToken);

        var availableAssignments = await groupAssignmentService.GetAvailableAssignmentsAsync(groupId, cancellationToken);
        var groupAssignments = await groupAssignmentService.GetGroupAssignmentsAsync(groupId, cancellationToken);

        var model = new GroupAssignmentAddFormViewModel
        {
            GroupId = groupId,
            GroupName = group.Name,
            AvailableAssignments = mapper.Map<IReadOnlyCollection<AvailableAssignmentViewModel>>(availableAssignments),
            GroupAssignments = groupAssignments.Select(x => new GroupAssignmentViewModel { Id = x.Id, Name = x.Name }).ToList(),
            CreateModel = new GroupAssignmentCreateViewModel { GroupId = groupId }
        };

        return View(model);
    }

    /// <summary>
    /// Добавление задания в группу
    /// </summary>
    [HttpPost("add")]
    [ValidateModel<GroupAssignmentCreateModel>(nameof(Add))]
    public async Task<IActionResult> Add(int groupId, GroupAssignmentAddFormViewModel formModel, CancellationToken cancellationToken)
    {
        formModel.CreateModel.GroupId = groupId;
        var serviceModel = mapper.Map<GroupAssignmentCreateModel>(formModel.CreateModel);
        await groupAssignmentService.AddGroupAssignment(serviceModel, cancellationToken);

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
