using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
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
    private readonly IMapper mapper;
    private readonly IValidateService validateService;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="LearnerController"/>
    /// </summary>
    public LearnerController(ILearnerService learnerService,
        IMapper mapper,
        IValidateService validateService)
    {
        this.learnerService = learnerService;
        this.mapper = mapper;
        this.validateService = validateService;
    }

    /// <summary>
    /// Отображение списка учеников
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(int groupId, CancellationToken cancellationToken)
    {
        var learners = await learnerService.GetAllByGroupIdAsync(groupId, cancellationToken);
        var learnerIndex = new LearnerIndexViewModel
        {
            GroupId = groupId,
            Learners = mapper.Map<IReadOnlyCollection<GroupMemberViewModel>>(learners),
        };

        return View(learnerIndex);
    }

    /// <summary>
    /// Возвращает страницу редактирования обучающегося
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Update(int groupId, CancellationToken cancellationToken)
    {
        var learners = await learnerService.GetAllByGroupIdAsync(groupId, cancellationToken);
        var learnerIndex = new LearnerIndexViewModel
        {
            GroupId = groupId,
            Learners = mapper.Map<IReadOnlyCollection<GroupMemberViewModel>>(learners),
        };

        return View(learnerIndex);
    }

    // /// <summary>
    // /// Возвращает страницу редактирования обучающегося
    // /// </summary>
    // [HttpPut]
    // public async Task<IActionResult> Update(LearnerEditViewModel model, CancellationToken cancellationToken)
    // {
    //
    //
    //     return View(learnerIndex);
    // }
}
