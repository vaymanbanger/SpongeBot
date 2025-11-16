using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Group;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;
using NgSoftware.SpongeBot.Admin.Web.Models.Group;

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
    [HttpGet("Archive")]
    public async Task<IActionResult> Archive(CancellationToken cancellationToken)
    {
        var groups = await groupService.GetAllArchiveAsync(cancellationToken);
        var groupIndex = new GroupIndexViewModel
        {
            GroupCreateViewModel = new GroupCreateViewModel(),
            GroupViewModels = mapper.Map<IReadOnlyCollection<GroupViewModel>>(groups)
        };

        return View("Index",groupIndex);
    }

    /// <summary>
    /// Добавление группы
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Create(GroupIndexViewModel model,CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View("Index",model);
        }

        var requestModel = mapper.Map<GroupCreateModel>(model.GroupCreateViewModel);
        if (model.GroupCreateViewModel.Learners != null)
        {
            requestModel.Learners = ParseLearners(model.GroupCreateViewModel.Learners);
        }

        var groups = await groupService.CreateAsync(requestModel, cancellationToken);

        return RedirectToAction("Index");
    }

    private static ICollection<LearnerCreateModel> ParseLearners(string input)
    {
        var learners = new List<LearnerCreateModel>();
        if (string.IsNullOrWhiteSpace(input))
        {
            return learners;
        }

        var lines = input.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);

        foreach (var line in lines)
        {
            var words = line.Trim().Split([' '], StringSplitOptions.RemoveEmptyEntries);

            switch (words.Length)
            {
                case 2:
                    learners.Add(new LearnerCreateModel
                    {
                        LastName = words[0],
                        FirstName = words[1]
                    });
                    break;
                case 3:
                    learners.Add(new LearnerCreateModel
                    {
                        LastName = words[0],
                        FirstName = words[1],
                        Patronymic = words[2]
                    });
                    break;
            }
        }

        return learners;
    }
}

