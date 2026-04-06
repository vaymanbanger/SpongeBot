using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Assignment;
using NgSoftware.SpongeBot.Admin.Verifiers.Contracts;
using NgSoftware.SpongeBot.Admin.Web.Filters;
using NgSoftware.SpongeBot.Admin.Web.Models.Assignment;
using NgSoftware.SpongeBot.Admin.Web.Models.Verifier;

namespace NgSoftware.SpongeBot.Admin.Web.Controllers;

/// <summary>
/// Контроллер для работы с задачами
/// </summary>
[Authorize]
[Route("assignment")]
public class AssignmentController : Controller
{
    private readonly IAssignmentService assignmentService;
    private readonly IMapper mapper;
    private readonly IEnumerable<IVerifier> verifiers;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="AssignmentController"/>
    /// </summary>
    public AssignmentController(IAssignmentService assignmentService, IMapper mapper,
        IEnumerable<IVerifier> verifiers)
    {
        this.assignmentService = assignmentService;
        this.mapper = mapper;
        this.verifiers = verifiers;
    }

    /// <summary>
    /// Отображение активных заданий
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(AssignmentModelFilter filter, CancellationToken cancellationToken)
    {
        var models = await assignmentService.GetAll(filter, cancellationToken);
        var assignments = mapper.Map<IReadOnlyCollection<AssignmentTableViewModel>>(models);

        foreach (var viewModel in assignments)
        {
            viewModel.Verifiers = MapVerifiers(viewModel.VerifierIds);
        }

        return View(nameof(Index), assignments);
    }

    /// <summary>
    /// Форма добавления задания
    /// </summary>
    [HttpGet("create")]
    public IActionResult Create()
    {
        var model = new AssignmentCreateViewModel
        {
            AvailableVerifiers = MapAllVerifiers()
        };

        return View(model);
    }

    /// <summary>
    /// Добавление задания
    /// </summary>
    [HttpPost("create")]
    [ValidateModel<AssignmentCreateModel>(nameof(Index))]
    public async Task<IActionResult> Create(AssignmentCreateViewModel model, CancellationToken cancellationToken)
    {
        var requestModel = mapper.Map<AssignmentCreateModel>(model);
        requestModel.VerifierIds = model.SelectedVerifierIds;
        await assignmentService.Create(requestModel, cancellationToken);

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Форма редактирования задания
    /// </summary>
    [HttpGet("{id:int}/update")]
    public async Task<IActionResult> Update(int id, CancellationToken cancellationToken)
    {
        var model = await assignmentService.GetById(id, cancellationToken);
        var requestModel = mapper.Map<AssignmentViewModel>(model);
        requestModel.AvailableVerifiers = MapAllVerifiers();

        return View(requestModel);
    }

    /// <summary>
    /// Редактирование задания
    /// </summary>
    [HttpPost("{id:int}/update")]
    [ValidateModel<AssignmentModel>(nameof(Index))]
    public async Task<IActionResult> Update(AssignmentViewModel model, int id, CancellationToken cancellationToken)
    {
        model.Id = id;

        await SetAssignmentPicture(model, id, cancellationToken);

        var requestModel = mapper.Map<AssignmentModel>(model);
        await assignmentService.Update(requestModel, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Удаление задания
    /// </summary>
    [HttpPost("{id:int}/delete")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await assignmentService.Delete(id, cancellationToken);

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Отображение формы архивных заданий
    /// </summary>
    [HttpGet("archive")]
    public async Task<IActionResult> Archive(AssignmentModelFilter filter, CancellationToken cancellationToken)
    {
        filter.OnlyDeleted = true;
        var models = await assignmentService.GetAll(filter, cancellationToken);
        var assignments = mapper.Map<IReadOnlyCollection<AssignmentTableViewModel>>(models);

        foreach (var viewModel in assignments)
        {
            viewModel.Verifiers = MapVerifiers(viewModel.VerifierIds);
        }

        return View(nameof(Index), assignments);
    }

    /// <summary>
    /// Восстановление архивного задания
    /// </summary>
    [HttpPost("{id:int}/recover")]
    public async Task<IActionResult> Recover(int id, CancellationToken cancellationToken)
    {
        await assignmentService.Recover(id, cancellationToken);

        return RedirectToAction(nameof(Index));
    }

    private List<VerifierViewModel> MapVerifiers(IEnumerable<Guid> ids)
    {
        var lookup = verifiers.ToDictionary(v => v.Id);

        return ids
            .Where(lookup.ContainsKey)
            .Select(id => new VerifierViewModel
            {
                Id = id,
                Name = lookup[id].Name,
                Icon = lookup[id].Icon
            })
            .ToList();
    }

    private List<VerifierViewModel> MapAllVerifiers()
    {
        return verifiers
            .Select(x => new VerifierViewModel
            {
                Id = x.Id,
                Name = x.Name,
                Icon = x.Icon
            })
            .ToList();
    }

    private async Task SetAssignmentPicture(AssignmentViewModel model, int id, CancellationToken cancellationToken)
    {
        var removePictureKey = "RemovePicture";
        var trueValue = "true";

        var shouldRemovePicture = Request.Form[removePictureKey] == trueValue;

        if (shouldRemovePicture)
        {
            model.Picture = null;
            return;
        }

        if (model.PictureFile is { Length: > 0 })
        {
            using var memoryStream = new MemoryStream();
            await model.PictureFile.CopyToAsync(memoryStream, cancellationToken);
            model.Picture = memoryStream.ToArray();
            return;
        }

        var currentAssignment = await assignmentService.GetById(id, cancellationToken);
        model.Picture = currentAssignment?.Picture;
    }
}
