using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.AddGroupRequest;
using NgSoftware.SpongeBot.Admin.Web.Models.AddGroupRequest;
using NgSoftware.SpongeBot.Admin.Web.Models.Group;
using NgSoftware.SpongeBot.Common.Core.Contracts;
using NgSoftware.SpongeBot.Common.Mvc.Extensions;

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
    private readonly IQrCodeGenerator qrCodeGenerator;
    private readonly IParserService parserService;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="AddGroupRequestController"/>
    /// </summary>
    public AddGroupRequestController(IAddGroupRequestService addGroupRequestService, IMapper mapper,
        IValidateService validateService,
        IQrCodeGenerator qrCodeGenerator,
        IParserService parserService)
    {
        this.addGroupRequestService = addGroupRequestService;
        this.mapper = mapper;
        this.validateService = validateService;
        this.qrCodeGenerator = qrCodeGenerator;
        this.parserService = parserService;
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
    [HttpGet("prompt")]
    public IActionResult Prompt()
    {
        var model = new AddGroupRequestCreateViewModel();
        return View(model);
    }

    /// <summary>
    /// Добавление запроса на группу
    /// </summary>
    [HttpPost("prompt")]
    public async Task<IActionResult> Prompt(AddGroupRequestCreateViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(nameof(Prompt), model);
        }
        var requestModel = mapper.Map<CreateAddGroupRequestModel>(model);

        var validationResult = await validateService.ValidateAsync(requestModel, cancellationToken);
        if (!validationResult.IsValid)
        {
            ModelState.AddServerErrors(validationResult.Errors);
            return View(nameof(Prompt), model);
        }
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
        var requestModel = mapper.Map<AddGroupRequestViewModel>(model);

        return View(requestModel);
    }

    /// <summary>
    /// Редактирование запроса на группу
    /// </summary>
    [HttpPost("{id:int}/update")]
    public async Task<IActionResult> UpdateDetails(AddGroupRequestViewModel model, int id, CancellationToken cancellationToken)
    {
        model.Id = id;
        if (!ModelState.IsValid)
        {
            return View(nameof(Details), model);
        }

        var addGroupRequest = mapper.Map<AddGroupRequestModel>(model);
        var validationResult = await validateService.ValidateAsync(addGroupRequest, cancellationToken);
        if (!validationResult.IsValid)
        {
            ModelState.AddServerErrors(validationResult.Errors);
            return View(nameof(Details), model);
        }
        await addGroupRequestService.Update(addGroupRequest, cancellationToken);

        return RedirectToAction(nameof(Requests));
    }

    /// <summary>
    /// Принятие запроса на группу
    /// </summary>
    [HttpPost("{id:int}/accept")]
    public async Task<IActionResult> Accept(AddGroupRequestViewModel model, int id, CancellationToken cancellationToken)
    {
        model.Id = id;
        if (!ModelState.IsValid)
        {
            return View(nameof(Details), model);
        }

        var requestModel = mapper.Map<AddGroupRequestModelForAccept>(model);
        requestModel.Learners = parserService.ParseLearners(model.Learners);

        var validationResult = await validateService.ValidateAsync(requestModel, cancellationToken);
        if (!validationResult.IsValid)
        {
            ModelState.AddServerErrors(validationResult.Errors);
            return View(nameof(Details), model);
        }

        await addGroupRequestService.Accept(requestModel, cancellationToken);

        return RedirectToAction(nameof(Index), nameof(Group));
    }

    /// <summary>
    /// Генерация QR-кода
    /// </summary>
    [HttpGet("qr/{id:int}")]
    public IActionResult GenerateQrCode(int id)
    {
        var targetUrl = Url.Action(nameof(AnonymousUpdate),
            nameof(AddGroupRequest), new { id }, Request.Scheme);
        var svg = qrCodeGenerator.GenerateQrSvg(targetUrl!);

        return Content(svg, "image/svg+xml");
    }

    /// <summary>
    /// Анонимная форма запроса на создание группы
    /// </summary>
    [AllowAnonymous]
    [HttpGet("create/{id:int}")]
    public async Task<IActionResult> AnonymousUpdate(int id, CancellationToken cancellationToken)
    {
        var model = await addGroupRequestService.GetById(id, cancellationToken);
        var requestModel = mapper.Map<AddGroupRequestViewModel>(model);

        return View(requestModel);
    }

    /// <summary>
    /// Анонимное редактирование запроса на группы
    /// </summary>
    [AllowAnonymous]
    [HttpPost("create/{id:int}")]
    public async Task<IActionResult> AnonymousUpdate(AddGroupRequestViewModel model, int id, CancellationToken cancellationToken)
    {
        model.Id = id;
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        var addGroupRequest = mapper.Map<AddGroupRequestModel>(model);
        var validationResult = await validateService.ValidateAsync(addGroupRequest, cancellationToken);
        if (!validationResult.IsValid)
        {
            ModelState.AddServerErrors(validationResult.Errors);
            return View(nameof(AnonymousUpdate), model);
        }
        await addGroupRequestService.Update(addGroupRequest, cancellationToken);
        return RedirectToAction(nameof(AnonymousUpdate));
    }
}
