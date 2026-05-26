using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Exceptions;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;
using NgSoftware.SpongeBot.Admin.Web.Models.Learner;
using NgSoftware.SpongeBot.Common.Core.Contracts;

namespace NgSoftware.SpongeBot.Admin.Web.Controllers;

/// <summary>
/// Контроллер для работы с обучающимися
/// </summary>
[Authorize]
public sealed class LearnerController : Controller
{
    private readonly ILearnerService learnerService;
    private readonly IGroupService groupService;
    private readonly IMapper mapper;
    private readonly IValidateService validateService;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="LearnerController"/>
    /// </summary>
    public LearnerController(ILearnerService learnerService,
        IGroupService groupService,
        IMapper mapper,
        IValidateService validateService)
    {
        this.learnerService = learnerService;
        this.mapper = mapper;
        this.validateService = validateService;
        this.groupService = groupService;
    }

    /// <summary>
    /// Отображение списка учеников
    /// </summary>
    [HttpGet("group/{groupId:int}/learners")]
    public async Task<IActionResult> Index(int groupId, CancellationToken cancellationToken)
    {
        var learners = await learnerService.GetAllByGroupIdAsync(groupId, cancellationToken);
        var group = await groupService.GetWithArchiveByIdAsync(groupId, cancellationToken);
        var learnerIndex = new LearnerIndexViewModel
        {
            GroupId = groupId,
            GroupName = group.Name,
            Learners = mapper.Map<IReadOnlyCollection<GroupMemberViewModel>>(learners),
        };

        return View(learnerIndex);
    }

    /// <summary>
    /// Возвращает страницу редактирования обучающегося
    /// </summary>
    [HttpGet("group/{groupId:int}/learners/{learnerId:int}/update")]
    public async Task<IActionResult> Update(int groupId, int learnerId, CancellationToken cancellationToken)
    {
        var learner = await learnerService.GetByIdAsync(learnerId, cancellationToken);
        var group = await groupService.GetWithArchiveByIdAsync(groupId, cancellationToken);
        var learnerUpdate = new LearnerUpdateViewModel
        {
            GroupId = groupId,
            GroupName = group.Name,
            Learner = mapper.Map<LearnerEditViewModel>(learner)
        };

        return View(learnerUpdate);
    }

    /// <summary>
    /// Обновляет обучающегося
    /// </summary>
    [HttpPost("group/{groupId:int}/learners/{learnerId:int}/update")]
    public async Task<IActionResult> Update(int groupId, LearnerUpdateViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            var group = await groupService.GetWithArchiveByIdAsync(groupId, cancellationToken);
            model.GroupId = groupId;
            model.GroupName = group?.Name ?? string.Empty;
            return View(nameof(Update), model);
        }

        var learner = mapper.Map<LearnerEditModel>(model.Learner);

        await validateService.ValidateAsync(learner, cancellationToken);
        await learnerService.UpdateAsync(learner, cancellationToken);

        return RedirectToAction(nameof(Index), new { groupId });
    }

    /// <summary>
    /// Восстанавливает обучающегося
    /// </summary>
    [HttpPost("group/{groupId:int}/learners/{learnerId:int}/recovery")]
    public async Task<IActionResult> Recovery(int groupId, int learnerId, CancellationToken cancellationToken)
    {
        await learnerService.RecoverAsync(learnerId, cancellationToken);
        return RedirectToAction(nameof(Index), new { groupId });
    }

    /// <summary>
    /// Удаляет обучающегося
    /// </summary>
    [HttpPost("group/{groupId:int}/learners/{learnerId:int}/delete")]
    public async Task<IActionResult> Delete(int groupId, int learnerId, CancellationToken cancellationToken)
    {
        await learnerService.DeleteAsync(learnerId, cancellationToken);
        return RedirectToAction(nameof(Index), new { groupId });
    }

    /// <summary>
    /// Возвращает страницу создания обучающегося
    /// </summary>
    [HttpGet("group/{groupId:int}/learners/add")]
    public async Task<IActionResult> Add(int groupId, CancellationToken cancellationToken)
    {
        var learner = new LearnerEditViewModel();
        var group = await groupService.GetWithArchiveByIdAsync(groupId, cancellationToken);
        var learnerAdd = new LearnerUpdateViewModel
        {
            GroupId = groupId,
            GroupName = group.Name,
            Learner = learner
        };

        return View(nameof(Update), learnerAdd);
    }

    /// <summary>
    /// Добавляет обучающегося
    /// </summary>
    [HttpPost("group/{groupId:int}/learners/add")]
    public async Task<IActionResult> Add(int groupId, LearnerUpdateViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            var group = await groupService.GetWithArchiveByIdAsync(groupId, cancellationToken);
            model.GroupId = groupId;
            model.GroupName = group?.Name ?? string.Empty;
            return View(nameof(Update), model);
        }

        var learner = mapper.Map<LearnerCreateModel>(model.Learner);
        learner.GroupId = groupId;

        await validateService.ValidateAsync(learner, cancellationToken);
        await learnerService.CreateAsync(learner, cancellationToken);

        return RedirectToAction(nameof(Index), new { groupId });
    }

    /// <summary>
    /// Отображение успеваемости обучающегося
    /// </summary>
    [HttpGet("group/{groupId:int}/learners/{learnerId:int}/performance")]
    public async Task<IActionResult> Performance(int groupId, int learnerId, CancellationToken cancellationToken)
    {
        var performance = await learnerService.GetPerformanceAsync(learnerId, groupId, cancellationToken);
        var viewModel = mapper.Map<LearnerPerformanceViewModel>(performance);

        return View(viewModel);
    }

    /// <summary>
    /// Установка оценки обучающемуся
    /// </summary>
    [HttpPost("group/{groupId:int}/learners/{learnerId:int}/performance/set-rate")]
    public async Task<IActionResult> SetRate(int groupId, int learnerId, int groupAssignmentId, int rate, CancellationToken cancellationToken)
    {
        try
        {
            await learnerService.SetRateAsync(groupAssignmentId, learnerId, rate, cancellationToken);
            return Json(new { success = true });
        }
        catch (SpongeBotNotFoundByIdException<GroupAssignment> ex)
        {
            return NotFound(new { success = false, error = ex.Message });
        }
        catch (SpongeBotValidationException ex)
        {
            return BadRequest(new { success = false, error = string.Join("; ", ex.Errors.Select(e => e.Message)) });
        }
    }
}
