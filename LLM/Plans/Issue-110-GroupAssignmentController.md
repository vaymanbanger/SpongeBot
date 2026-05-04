# Контроллер GroupAssignmentController — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Создать `GroupAssignmentController` с CRUD-экшенами для управления заданиями группы: добавление, редактирование, перемещение, удаление.

**Issue:** [#110](https://git.ngsoftware.ru/ahatornn/GithubBotApp/issues/110) — Контроллер
**Основная задача:** [#85](https://git.ngsoftware.ru/ahatornn/GithubBotApp/issues/85) — CRUD задания группы
**Предыдущие этапы:** #107 (DTO + маппинг) → #108 (Сервис) → #109 (Валидация) — все завершены
**Этап:** 5 из N
**Дата:** 2026-05-03

---

## Контекст

### Что уже существует

| Компонент | Путь | Статус |
|-----------|------|--------|
| `IGroupAssignmentService` | `Services.Contracts/IGroupAssignmentService.cs` | ✅ 4 метода: Add, Edit, Move, Delete |
| `GroupAssignmentService` | `Services/GroupAssignmentService.cs` | ✅ Реализация |
| `GroupAssignmentCreateModel` (service) | `Services.Contracts/Models/GroupAssignment/` | ✅ Поля: GroupId, AssignmentId, Color, RateType, StartDate, EndDate, Order |
| `GroupAssignmentEditModel` (service) | `Services.Contracts/Models/GroupAssignment/` | ✅ Поля: Id, AssignmentId, Color, RateType, StartDate, EndDate, Order |
| `GroupAssignmentMoveModel` (service) | `Services.Contracts/Models/GroupAssignment/` | ✅ Поля: Id, NewOrder |
| `AvailableAssignmentModel` (service) | `Services.Contracts/Models/GroupAssignment/` | ✅ Поля: Id, Name, Description, VerifierIds |
| `GroupAssignmentCreateViewModel` | `Web/Models/GroupAssignment/` | ✅ |
| `GroupAssignmentEditViewModel` | `Web/Models/GroupAssignment/` | ✅ |
| `GroupAssignmentMoveViewModel` | `Web/Models/GroupAssignment/` | ✅ |
| `AvailableAssignmentViewModel` | `Web/Models/GroupAssignment/` | ✅ |
| `GroupAssignmentCreateModelValidator` | `Services/Validation/GroupAssignment/` | ✅ FluentValidation |
| `GroupAssignmentEditModelValidator` | `Services/Validation/GroupAssignment/` | ✅ FluentValidation |
| MvcProfile маппинги | `Web/AutoMapper/MvcProfile.cs` | ✅ ViewModel ↔ ServiceModel для всех моделей |
| `IGroupAssignmentReadRepository` | `Repositories.Contracts/ReadRepositories/` | ✅ `GetByGroupIdAsync`, `GetAvailableAssignmentsAsync`, `GetByIdAsync` |
| `AvailableAssignmentData` (repo DTO) | `Repositories.Contracts/Models/GroupAssignment/` | ✅ |

### Что нужно создать

| Компонент | Действие |
|-----------|----------|
| `GroupAssignmentController` | **Создать** — MVC контроллер |
| `IGroupAssignmentService` | **Изменить** — добавить read-методы для форм Add/Edit |

### Важный момент: read-методы в сервисе

Текущий `IGroupAssignmentService` содержит только write-операции (Add, Edit, Move, Delete). Контроллеру для GET-экшенов Add и Edit нужны read-данные:
- **Список доступных заданий** (не добавленных в группу) — через `IGroupAssignmentReadRepository.GetAvailableAssignmentsAsync`
- **Список заданий группы** (для выпадающего списка позиционирования) — через `IGroupAssignmentReadRepository.GetByGroupIdAsync`
- **GroupAssignment по Id** (для Edit GET) — через `IGroupAssignmentReadRepository.GetByIdAsync`

Архитектурный подход: добавить read-методы в `IGroupAssignmentService` + `GroupAssignmentService`, чтобы контроллер зависел только от сервисного слоя, а не от репозиториев. Это соответствует паттерну проекта — все контроллеры работают через сервисы.

---

## File Structure

| Action | File | Responsibility |
|--------|------|----------------|
| Create | `SpongeBot/Admin/SpongeBot.Admin.Web/Controllers/GroupAssignmentController.cs` | MVC контроллер CRUD заданий группы |
| Modify | `SpongeBot/Admin/SpongeBot.Admin.Services.Contracts/IGroupAssignmentService.cs` | Добавить read-методы |
| Modify | `SpongeBot/Admin/SpongeBot.Admin.Services/GroupAssignmentService.cs` | Реализовать read-методы |

---

## Task 1: Добавить read-методы в IGroupAssignmentService

**Files:**
- Modify: `SpongeBot/Admin/SpongeBot.Admin.Services.Contracts/IGroupAssignmentService.cs`

- [ ] **Step 1: Добавить 3 read-метода в интерфейс**

```csharp
/// <summary>
/// Получить доступные задания для добавления в группу
/// </summary>
Task<IReadOnlyCollection<AvailableAssignmentModel>> GetAvailableAssignmentsAsync(int groupId, CancellationToken cancellationToken);

/// <summary>
/// Получить все задания группы (для выпадающего списка позиционирования)
/// </summary>
Task<IReadOnlyCollection<GroupAssignmentModel>> GetGroupAssignmentsAsync(int groupId, CancellationToken cancellationToken);

/// <summary>
/// Получить задание группы по идентификатору для редактирования
/// </summary>
Task<GroupAssignmentEditModel?> GetGroupAssignmentByIdAsync(int groupAssignmentId, CancellationToken cancellationToken);
```

**Примечание:** `GroupAssignmentModel` — новый DTO для возврата списка заданий группы. Содержит Id и Name (через .Include(x => x.Assignment)). Альтернатива — возвращать `AvailableAssignmentModel` повторно, но это семантически некорректно (у задания в группе уже есть свой Id — `GroupAssignment.Id`, а не `Assignment.Id`).

Нужна новая модель:

```csharp
// Services.Contracts/Models/GroupAssignment/GroupAssignmentModel.cs
namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment;

/// <summary>
/// Модель задания группы для отображения в выпадающих списках
/// </summary>
public class GroupAssignmentModel
{
    /// <summary>
    /// Идентификатор задания группы
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название задания
    /// </summary>
    public string Name { get; set; } = string.Empty;
}
```

---

## Task 2: Реализовать read-методы в GroupAssignmentService

**Files:**
- Modify: `SpongeBot/Admin/SpongeBot.Admin.Services/GroupAssignmentService.cs`

- [ ] **Step 1: Реализовать 3 read-метода в сервисе**

```csharp
async Task<IReadOnlyCollection<AvailableAssignmentModel>> IGroupAssignmentService.GetAvailableAssignmentsAsync(
    int groupId, CancellationToken cancellationToken)
{
    var available = await groupAssignmentReadRepository.GetAvailableAssignmentsAsync(groupId, cancellationToken);
    return mapper.Map<IReadOnlyCollection<AvailableAssignmentModel>>(available);
}

async Task<IReadOnlyCollection<GroupAssignmentModel>> IGroupAssignmentService.GetGroupAssignmentsAsync(
    int groupId, CancellationToken cancellationToken)
{
    var assignments = await groupAssignmentReadRepository.GetByGroupIdAsync(groupId, cancellationToken);
    return assignments.Select(x => new GroupAssignmentModel
    {
        Id = x.Id,
        Name = x.Assignment?.Name ?? string.Empty
    }).ToReadOnlyCollection();
}

async Task<GroupAssignmentEditModel?> IGroupAssignmentService.GetGroupAssignmentByIdAsync(
    int groupAssignmentId, CancellationToken cancellationToken)
{
    var entity = await groupAssignmentReadRepository.GetByIdAsync(groupAssignmentId, cancellationToken);
    return entity is null ? null : mapper.Map<GroupAssignmentEditModel>(entity);
}
```

---

## Task 3: Создать GroupAssignmentController

**Files:**
- Create: `SpongeBot/Admin/SpongeBot.Admin.Web/Controllers/GroupAssignmentController.cs`
- Reference: `Controllers/GroupController.cs` (паттерн маршрутизации)
- Reference: `Controllers/AssignmentController.cs` (паттерн ValidateModel)

### Контроллер — структура

```csharp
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
}
```

**Зависимости (конструктор):**
- `IGroupAssignmentService groupAssignmentService` — CRUD операции + read-методы
- `IMapper mapper` — маппинг ViewModel ↔ ServiceModel
- `IGroupService groupService` — для проверки существования группы и получения Details (redirect target)

### Маршрутизация

Route prefix: `[Route("group/{groupId:int}/assignment")]`

| Экшен | Route | Метод | Описание |
|-------|-------|-------|----------|
| `Add` | `[HttpGet("add")]` | GET | Форма добавления задания в группу |
| `Add` | `[HttpPost("add")]` | POST | Обработка формы добавления |
| `Edit` | `[HttpGet("{groupAssignmentId:int}/edit")]` | GET | Форма редактирования |
| `Edit` | `[HttpPost("{groupAssignmentId:int}/edit")]` | POST | Обработка формы редактирования |
| `Move` | `[HttpPost("{groupAssignmentId:int}/move")]` | POST | Перемещение задания |
| `Delete` | `[HttpPost("{groupAssignmentId:int}/delete")]` | POST | Удаление задания |

### Redirect target

Все POST-экшены при успехе редиректят на Details группы:
```csharp
return RedirectToAction("Details", "Group", new { groupId });
```

Это маршрут `[HttpGet("{groupId:int}")]` в `GroupController`, т.е. `/group/{groupId}`.

---

- [ ] **Step 1: Создать файл контроллера с Add GET экшеном**

```csharp
/// <summary>
/// Форма добавления задания в группу
/// </summary>
[HttpGet("add")]
public async Task<IActionResult> Add(int groupId, CancellationToken cancellationToken)
{
    // Проверяем существование группы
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
        GroupAssignments = groupAssignments.Select(x => new GroupAssignmentViewModel { Id = x.Id, Name = x.Name }).ToList(),
        CreateModel = new GroupAssignmentCreateViewModel { GroupId = groupId }
    };

    return View(model);
}
```

**Примечание:** Нужна агрегирующая ViewModel для формы `Add`, содержащая:
- `GroupId` — id группы
- `GroupName` — название группы (для заголовка)
- `AvailableAssignments` — задания, доступные для добавления
- `GroupAssignments` — задания группы (для позиционирования)
- `CreateModel` — `GroupAssignmentCreateViewModel` (форма)

```csharp
// Web/Models/GroupAssignment/GroupAssignmentAddFormViewModel.cs
namespace NgSoftware.SpongeBot.Admin.Web.Models.GroupAssignment;

/// <summary>
/// Модель формы добавления задания в группу
/// </summary>
public class GroupAssignmentAddFormViewModel
{
    public int GroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public IReadOnlyCollection<AvailableAssignmentViewModel> AvailableAssignments { get; set; } = [];
    public IReadOnlyCollection<GroupAssignmentViewModel> GroupAssignments { get; set; } = [];
    public GroupAssignmentCreateViewModel CreateModel { get; set; } = new();
}
```

```csharp
// Web/Models/GroupAssignment/GroupAssignmentViewModel.cs — простая модель для выпадающего списка
namespace NgSoftware.SpongeBot.Admin.Web.Models.GroupAssignment;

/// <summary>
/// Модель задания группы для выпадающих списков
/// </summary>
public class GroupAssignmentViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
```

- [ ] **Step 2: Реализовать Add POST экшен**

```csharp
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
```

- [ ] **Step 3: Реализовать Edit GET экшен**

```csharp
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
```

Нужна агрегирующая ViewModel для формы `Edit`:

```csharp
// Web/Models/GroupAssignment/GroupAssignmentEditFormViewModel.cs
namespace NgSoftware.SpongeBot.Admin.Web.Models.GroupAssignment;

/// <summary>
/// Модель формы редактирования задания группы
/// </summary>
public class GroupAssignmentEditFormViewModel
{
    public int GroupId { get; set; }
    public int GroupAssignmentId { get; set; }
    public IReadOnlyCollection<GroupAssignmentViewModel> GroupAssignments { get; set; } = [];
    public GroupAssignmentEditViewModel EditModel { get; set; } = new();
}
```

- [ ] **Step 4: Реализовать Edit POST экшен**

```csharp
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
```

- [ ] **Step 5: Реализовать Move POST экшен**

Перемещение вызывается из контекстного меню ведомости (перместить влево/вправо). Это POST-запрос с `Id` и `NewOrder`.

```csharp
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
```

- [ ] **Step 6: Реализовать Delete POST экшен**

```csharp
/// <summary>
/// Удаление задания группы
/// </summary>
[HttpPost("{groupAssignmentId:int}/delete")]
public async Task<IActionResult> Delete(int groupId, int groupAssignmentId, CancellationToken cancellationToken)
{
    await groupAssignmentService.DeleteGroupAssignment(groupAssignmentId, cancellationToken);

    return RedirectToAction("Details", "Group", new { groupId });
}
```

---

## Task 4: Сборка и проверка

- [ ] **Step 1: Запустить билд**

```bash
cd SpongeBot && dotnet build 2>&1
```

Expected: Build succeeded, 0 errors

- [ ] **Step 2: Запустить все тесты**

```bash
cd SpongeBot && dotnet test 2>&1
```

Expected: All tests PASS, 0 failed

- [ ] **Step 3: Если есть ошибки — исправить и закоммитить**

---

## Полный список новых файлов

```
SpongeBot/Admin/
├── SpongeBot.Admin.Web/
│   └── Controllers/
│       └── GroupAssignmentController.cs                    [НОВЫЙ]
│   └── Models/GroupAssignment/
│       ├── GroupAssignmentAddFormViewModel.cs              [НОВЫЙ]
│       ├── GroupAssignmentEditFormViewModel.cs             [НОВЫЙ]
│       └── GroupAssignmentViewModel.cs                     [НОВЫЙ]
├── SpongeBot.Admin.Services.Contracts/
│   └── Models/GroupAssignment/
│       └── GroupAssignmentModel.cs                         [НОВЫЙ]
```

## Полный список изменяемых файлов

```
SpongeBot/Admin/
├── SpongeBot.Admin.Services.Contracts/
│   └── IGroupAssignmentService.cs                          [ИЗМЕНЕНИЕ — добавить read-методы]
├── SpongeBot.Admin.Services/
│   └── GroupAssignmentService.cs                           [ИЗМЕНЕНИЕ — реализовать read-методы]
```

---

## Замечания по реализации

### Почему Route = `group/{groupId:int}/assignment`

Маршрут вложен в контекст группы (`/group/{groupId}/assignment/...`), т.к. задания группы логически принадлежат группе. Все POST-редиректы ведут на `/group/{groupId}` (Details). Это согласуется с задачей #85: «преподаватель переходит на страницу добавления при помощи выпадающего списка действий на странице ведомости группы».

### Почему Move не использует ValidateModel

Move — простая операция с 2 полями (Id, NewOrder), вызывается из контекстного меню (не из формы). Валидация на уровне FluentValidation не требуется — сервис сам проверяет существование GroupAssignment (кидает `SpongeBotNotFoundByIdException`).

### Почему Delete не принимает ViewModel

`DeleteGroupAssignment` принимает только `int groupAssignmentId` (по аналогии с `GroupController.Delete(int id)` и `AssignmentController.Delete(int id)`). Дополнительная модель не нужна.

### Почему нужны агрегирующие FormViewModel

Для GET-экшенов Add и Edit нужна не только форма, но и данные для выпадающих списков (доступные задания, задания группы). Эти данные упаковываются в агрегирующие ViewModel (`GroupAssignmentAddFormViewModel`, `GroupAssignmentEditFormViewModel`). Паттерн аналогичен `GroupIndexViewModel`, который содержит и `GroupCreateViewModel`, и список групп.

### MvcProfile — не требует изменений

Все маппинги ViewModel ↔ ServiceModel уже существуют в `MvcProfile.cs` (строки 91-94). Новые маппинги для `GroupAssignmentModel → GroupAssignmentViewModel` не нужны, т.к. `GroupAssignmentViewModel` заполняется вручную (не через AutoMapper) — это простая модель с Id и Name.

### ValidateModel и редирект при ошибке валидации

`[ValidateModel<TModel>(nameof(ViewName))]` при ошибке валидации возвращает `ViewResult` с указанным `viewName`. Для Add это `nameof(Add)` → View `Add.cshtml`. Для Edit это `nameof(Edit)` → View `Edit.cshtml`. ViewModel при этом возвращается в исходном виде, но `ModelState` содержит ошибки. Важно: при ошибке валидации выпадающие списки (AvailableAssignments, GroupAssignments) не будут заполнены, т.к. POST-экшен не заполняет их заново. Это стандартное поведение в проекте — `ValidateModel` не вызывает повторную загрузку данных.

**Опциональное улучшение:** можно переопределить поведение, чтобы при ошибке заново загружать данные для выпадающих списков. Но это выходит за рамки текущей задачи — View (CSHTML) будет реализован в отдельном этапе (frontend).
