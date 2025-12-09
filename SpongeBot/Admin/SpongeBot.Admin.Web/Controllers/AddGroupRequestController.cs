using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.AddGroupRequest;
using NgSoftware.SpongeBot.Admin.Web.Models.AddGroupRequest;
using NgSoftware.SpongeBot.Admin.Web.Models.Group;
using NgSoftware.SpongeBot.Common.Core.Contracts;

namespace NgSoftware.SpongeBot.Admin.Web.Controllers;

/// <summary>
/// Контроллер для работы с запросами на группу
/// </summary>
[Authorize]
[Route("group/requests")]
public class AddGroupRequestController : Controller
{
    private readonly IMapper mapper;
    private readonly IAddGroupRequestService addGroupRequestService;
    private readonly IValidateService validateService;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="AddGroupRequestController"/>
    /// </summary>
    public AddGroupRequestController(IAddGroupRequestService addGroupRequestService, IMapper mapper,
        IValidateService validateService)
    {
        this.addGroupRequestService = addGroupRequestService;
        this.mapper = mapper;
        this.validateService = validateService;
    }

    /// <summary>
    /// Отображение запросов на группу
    /// </summary>
    [HttpGet]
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
    /// Удаление запроса на группу
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await addGroupRequestService.Delete(id, cancellationToken);

        return RedirectToAction(nameof(Requests));
    }

    /// <summary>
    /// Форма добавления запроса на группу
    /// </summary>
    [HttpGet("create")]
    public IActionResult Create()
    {
        var model = new AddGroupRequestCreateViewModel();
        return View(model);
    }

    /// <summary>
    /// Добавление запроса на группу
    /// </summary>
    [HttpPost("create")]
    public async Task<IActionResult> Create(AddGroupRequestCreateViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View("Create", model);
        }
        var requestModel = mapper.Map<CreateAddGroupRequestModel>(model);

        await validateService.ValidateAsync(requestModel, cancellationToken);
        await addGroupRequestService.Create(requestModel, cancellationToken);

        return RedirectToAction(nameof(Requests));
    }

    /// <summary>
    /// Просмотр запроса на группу
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var model = await addGroupRequestService.GetById(id, cancellationToken);
        var requestModel = mapper.Map<AddGroupRequestTableViewModel>(model);

        return View(requestModel);
    }
}
