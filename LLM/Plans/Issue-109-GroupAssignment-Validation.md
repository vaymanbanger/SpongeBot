# Валидация CRUD заданий группы — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Создать FluentValidation валидаторы для моделей создания и редактирования заданий группы (`GroupAssignmentCreateModel`, `GroupAssignmentEditModel`).

**Architecture:** Два независимых валидатора, наследующих `AbstractValidator<T>` и реализующих `IAdminValidator`. Валидаторы инжектят read-репозитории для асинхронных проверок существования сущностей. Базовых общих правил нет — модели Create и Edit имеют разную структуру, поэтому паттерн с базовым классом (как в `AddGroupRequestBaseModelValidator<T>`) не применяется.

**Tech Stack:** FluentValidation, EF Core (in-memory для тестов), xUnit, FluentAssertions, FluentValidation.TestHelper

---

## File Structure

| Action | File | Responsibility |
|--------|------|---------------|
| Create | `SpongeBot/Admin/SpongeBot.Admin.Services/Validation/GroupAssignment/GroupAssignmentCreateModelValidator.cs` | Валидатор модели создания задания группы |
| Create | `SpongeBot/Admin/SpongeBot.Admin.Services/Validation/GroupAssignment/GroupAssignmentEditModelValidator.cs` | Валидатор модели редактирования задания группы |
| Create | `SpongeBot/Admin/SpongeBot.Admin.Services.Tests/ValidatorTests/GroupAssignment/GroupAssignmentCreateModelValidatorTests.cs` | Тесты валидатора создания |
| Create | `SpongeBot/Admin/SpongeBot.Admin.Services.Tests/ValidatorTests/GroupAssignment/GroupAssignmentEditModelValidatorTests.cs` | Тесты валидатора редактирования |

**Модели, которые валидируются** (уже существуют, НЕ создаются):
- `SpongeBot/Admin/SpongeBot.Admin.Services.Contracts/Models/GroupAssignment/GroupAssignmentCreateModel.cs` — поля: `GroupId`, `AssignmentId`, `Color`, `RateType`, `StartDate?`, `EndDate?`, `Order`
- `SpongeBot/Admin/SpongeBot.Admin.Services.Contracts/Models/GroupAssignment/GroupAssignmentEditModel.cs` — поля: `Id`, `AssignmentId`, `Color`, `RateType`, `StartDate?`, `EndDate?`, `Order`

**Зависимости валидаторов (read-репозитории):**
- `IGroupReadRepository` — проверка существования группы (`GetByIdAsync`)
- `IAssignmentReadRepository` — проверка существования задания (`GetById`)
- `IGroupAssignmentReadRepository` — проверка уникальности (GroupId, AssignmentId) и существования GroupAssignment (`GetByGroupIdAsync`, `GetByIdAsync`)

---

## Validation Rules Reference

### GroupAssignmentCreateModelValidator

| Property | Rule | Message |
|----------|------|---------|
| `GroupId` | `GreaterThan(0)` + `MustAsync` (группа существует) | "Группа не найдена" |
| `AssignmentId` | `GreaterThan(0)` + `MustAsync` (задание существует) | "Задание не найдено" |
| `AssignmentId` | `MustAsync` (задание ещё не добавлено в группу) | "Задание уже добавлено в группу" |
| `Color` | `NotEmpty()` + `Matches(@"^#[0-9A-Fa-f]{6}$")` + `MaximumLength(7)` | Сообщения на русском |
| `RateType` | `IsInEnum()` | "Некорректный тип оценки" |
| `StartDate` | `LessThanOrEqualTo(EndDate)` когда оба не null | "Дата начала должна быть раньше или равна дате окончания" |

### GroupAssignmentEditModelValidator

| Property | Rule | Message |
|----------|------|---------|
| `Id` | `GreaterThan(0)` + `MustAsync` (GroupAssignment существует) | "Задание группы не найдено" |
| `Color` | `NotEmpty()` + `Matches(@"^#[0-9A-Fa-f]{6}$")` + `MaximumLength(7)` | Сообщения на русском |
| `RateType` | `IsInEnum()` | "Некорректный тип оценки" |
| `StartDate` | `LessThanOrEqualTo(EndDate)` когда оба не null | "Дата начала должна быть раньше или равна дате окончания" |

---

## Task 1: GroupAssignmentCreateModelValidator — Failing Tests

**Files:**
- Create: `SpongeBot/Admin/SpongeBot.Admin.Services.Tests/ValidatorTests/GroupAssignment/GroupAssignmentCreateModelValidatorTests.cs`
- Reference: `SpongeBot/Admin/SpongeBot.Admin.Services/Validation/Group/GroupCreateModelValidatorTests.cs` (паттерн)
- Reference: `SpongeBot/Admin/SpongeBot.Admin.Repositories/ReadRepositories/GroupReadRepository.cs` (для конструктора репозитория)
- Reference: `SpongeBot/Admin/SpongeBot.Admin.Repositories/ReadRepositories/AssignmentReadRepository.cs` (для конструктора репозитория)
- Reference: `SpongeBot/Admin/SpongeBot.Admin.Repositories/ReadRepositories/GroupAssignmentReadRepository.cs` (для конструктора репозитория)

- [ ] **Step 1: Создать файл тестов с позитивным тестом и негативными тестами для обязательных полей**

Тестовый класс наследует `SpongeBotContextInMemory`. В конструкторе — инициализация валидатора с реальными репозиториями:
```csharp
validator = new GroupAssignmentCreateModelValidator(
    new GroupReadRepository(Context),
    new AssignmentReadRepository(Context),
    new GroupAssignmentReadRepository(Context, new Reader(Context)));
```

Пресет через `TestEntityProvider` для создания валидной модели по умолчанию.

Тесты (все `async Task`, `[Fact]`):
1. **`ValidationShouldWork`** — позитивный кейс, валидная модель. Assert: `result.ShouldNotHaveAnyValidationErrors()`
2. **`ValidationShouldThrowForZeroGroupId`** — `GroupId = 0`. Assert: `result.ShouldHaveValidationErrorFor(x => x.GroupId)`
3. **`ValidationShouldThrowForNotFoundGroup`** — `GroupId` несуществующей группы. Предварительно сохранить в БД сущности `Assignment`, но не `Group`. Assert: `result.ShouldHaveValidationErrorFor(x => x.GroupId)`
4. **`ValidationShouldThrowForZeroAssignmentId`** — `AssignmentId = 0`. Assert: `result.ShouldHaveValidationErrorFor(x => x.AssignmentId)`
5. **`ValidationShouldThrowForNotFoundAssignment`** — `AssignmentId` несуществующего задания. Сохранить `Group`, но не `Assignment`. Assert: `result.ShouldHaveValidationErrorFor(x => x.AssignmentId)`
6. **`ValidationShouldThrowForAlreadyAddedAssignment`** — создать и сохранить в БД `Group`, `Assignment`, `GroupAssignment` (связку). Затем в модели `GroupId` и `AssignmentId` от существующих сущностей. Assert: `result.ShouldHaveValidationErrorFor(x => x.AssignmentId)`
7. **`ValidationShouldThrowForEmptyColor`** — `Color = ""`. Assert: `result.ShouldHaveValidationErrorFor(x => x.Color)`
8. **`ValidationShouldThrowForInvalidColorFormat`** — `Color = "ZZZZZZZ"` / `"#12345"` / `"#12345678"`. Assert: `result.ShouldHaveValidationErrorFor(x => x.Color)`
9. **`ValidationShouldThrowForInvalidRateType`** — `RateType = (RateType)999`. Assert: `result.ShouldHaveValidationErrorFor(x => x.RateType)`
10. **`ValidationShouldThrowForStartDateAfterEndDate`** — `StartDate` = завтра, `EndDate` = вчера. Assert: `result.ShouldHaveValidationErrorFor(x => x.StartDate)`
11. **`ValidationShouldNotThrowForNullDates`** — `StartDate = null`, `EndDate = null`. Assert: `result.ShouldNotHaveAnyValidationErrors()`
12. **`ValidationShouldNotThrowForEqualDates`** — `StartDate = EndDate = DateTime.Today`. Assert: `result.ShouldNotHaveAnyValidationErrors()`

- [ ] **Step 2: Запустить тесты, убедиться что они падают (валидаторы ещё не существуют)**

Run: `cd SpongeBot && dotnet test Admin/SpongeBot.Admin.Services.Tests --filter "FullyQualifiedName~GroupAssignmentCreateModelValidatorTests" -v n 2>&1`
Expected: Build error / compilation error — тип `GroupAssignmentCreateModelValidator` не найден

---

## Task 2: GroupAssignmentCreateModelValidator — Implementation

**Files:**
- Create: `SpongeBot/Admin/SpongeBot.Admin.Services/Validation/GroupAssignment/GroupAssignmentCreateModelValidator.cs`
- Reference: `SpongeBot/Admin/SpongeBot.Admin.Services/Validation/Group/GroupCreateModelValidator.cs` (паттерн инжекта репозитория)
- Reference: `SpongeBot/Admin/SpongeBot.Admin.Services/Validation/IAdminValidator.cs` (маркерный интерфейс)

- [ ] **Step 1: Реализовать валидатор**

```csharp
using FluentValidation;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment;

namespace NgSoftware.SpongeBot.Admin.Services.Validation.GroupAssignment;

public class GroupAssignmentCreateModelValidator : AbstractValidator<GroupAssignmentCreateModel>, IAdminValidator
{
    public GroupAssignmentCreateModelValidator(
        IGroupReadRepository groupReadRepository,
        IAssignmentReadRepository assignmentReadRepository,
        IGroupAssignmentReadRepository groupAssignmentReadRepository)
    {
        RuleFor(x => x.GroupId)
            .GreaterThan(0).WithMessage("Идентификатор группы должен быть больше нуля")
            .MustAsync(async (groupId, ct) =>
                await groupReadRepository.GetByIdAsync(groupId, ct) is not null)
            .WithMessage("Группа не найдена");

        RuleFor(x => x.AssignmentId)
            .GreaterThan(0).WithMessage("Идентификатор задания должен быть больше нуля")
            .MustAsync(async (assignmentId, ct) =>
                await assignmentReadRepository.GetById(assignmentId, ct) is not null)
            .WithMessage("Задание не найдено")
            .MustAsync(async (model, assignmentId, ct) =>
            {
                var existing = await groupAssignmentReadRepository.GetByGroupIdAsync(model.GroupId, ct);
                return !existing.Any(x => x.AssignmentId == assignmentId);
            })
            .WithMessage("Задание уже добавлено в группу");

        RuleFor(x => x.Color)
            .NotEmpty().WithMessage("Цвет обязателен для заполнения")
            .Matches(@"^#[0-9A-Fa-f]{6}$").WithMessage("Цвет должен быть в формате HEX (#RRGGBB)")
            .MaximumLength(7).WithMessage("Цвет должен быть не длиннее 7 символов");

        RuleFor(x => x.RateType)
            .IsInEnum().WithMessage("Некорректный тип оценки");

        RuleFor(x => x.StartDate)
            .LessThanOrEqualTo(x => x.EndDate)
            .When(x => x.StartDate.HasValue && x.EndDate.HasValue)
            .WithMessage("Дата начала должна быть раньше или равна дате окончания");
    }
}
```

- [ ] **Step 2: Запустить тесты, убедиться что они проходят**

Run: `cd SpongeBot && dotnet test Admin/SpongeBot.Admin.Services.Tests --filter "FullyQualifiedName~GroupAssignmentCreateModelValidatorTests" -v n 2>&1`
Expected: All tests PASS

---

## Task 3: GroupAssignmentEditModelValidator — Failing Tests

**Files:**
- Create: `SpongeBot/Admin/SpongeBot.Admin.Services.Tests/ValidatorTests/GroupAssignment/GroupAssignmentEditModelValidatorTests.cs`

- [ ] **Step 1: Создать файл тестов**

Setup: В конструкторе — реальный `GroupAssignmentReadRepository` (для `GetByIdAsync`).

Тесты (все `async Task`, `[Fact]`):
1. **`ValidationShouldWork`** — создать в БД `Group` + `Assignment` + `GroupAssignment`. В модели `Id` = GroupAssignment.Id, валидные данные. Assert: `result.ShouldNotHaveAnyValidationErrors()`
2. **`ValidationShouldThrowForZeroId`** — `Id = 0`. Assert: `result.ShouldHaveValidationErrorFor(x => x.Id)`
3. **`ValidationShouldThrowForNotFoundGroupAssignment`** — `Id` = несуществующий. Assert: `result.ShouldHaveValidationErrorFor(x => x.Id)`
4. **`ValidationShouldThrowForEmptyColor`** — `Color = ""`. Assert: `result.ShouldHaveValidationErrorFor(x => x.Color)`
5. **`ValidationShouldThrowForInvalidColorFormat`** — невалидные HEX-строки. Assert: `result.ShouldHaveValidationErrorFor(x => x.Color)`
6. **`ValidationShouldThrowForInvalidRateType`** — `RateType = (RateType)999`. Assert: `result.ShouldHaveValidationErrorFor(x => x.RateType)`
7. **`ValidationShouldThrowForStartDateAfterEndDate`** — `StartDate` > `EndDate`. Assert: `result.ShouldHaveValidationErrorFor(x => x.StartDate)`
8. **`ValidationShouldNotThrowForNullDates`** — `StartDate = null`, `EndDate = null`. Assert: `result.ShouldNotHaveAnyValidationErrors()`
9. **`ValidationShouldNotThrowForEqualDates`** — `StartDate = EndDate`. Assert: `result.ShouldNotHaveAnyValidationErrors()`

- [ ] **Step 2: Запустить тесты, убедиться что они падают**

Run: `cd SpongeBot && dotnet test Admin/SpongeBot.Admin.Services.Tests --filter "FullyQualifiedName~GroupAssignmentEditModelValidatorTests" -v n 2>&1`
Expected: Build error — тип `GroupAssignmentEditModelValidator` не найден


---

## Task 4: GroupAssignmentEditModelValidator — Implementation

**Files:**
- Create: `SpongeBot/Admin/SpongeBot.Admin.Services/Validation/GroupAssignment/GroupAssignmentEditModelValidator.cs`

- [ ] **Step 1: Реализовать валидатор**

```csharp
using FluentValidation;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment;

namespace NgSoftware.SpongeBot.Admin.Services.Validation.GroupAssignment;

public class GroupAssignmentEditModelValidator : AbstractValidator<GroupAssignmentEditModel>, IAdminValidator
{
    public GroupAssignmentEditModelValidator(IGroupAssignmentReadRepository groupAssignmentReadRepository)
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Идентификатор задания группы должен быть больше нуля")
            .MustAsync(async (id, ct) =>
                await groupAssignmentReadRepository.GetByIdAsync(id, ct) is not null)
            .WithMessage("Задание группы не найдено");

        RuleFor(x => x.Color)
            .NotEmpty().WithMessage("Цвет обязателен для заполнения")
            .Matches(@"^#[0-9A-Fa-f]{6}$").WithMessage("Цвет должен быть в формате HEX (#RRGGBB)")
            .MaximumLength(7).WithMessage("Цвет должен быть не длиннее 7 символов");

        RuleFor(x => x.RateType)
            .IsInEnum().WithMessage("Некорректный тип оценки");

        RuleFor(x => x.StartDate)
            .LessThanOrEqualTo(x => x.EndDate)
            .When(x => x.StartDate.HasValue && x.EndDate.HasValue)
            .WithMessage("Дата начала должна быть раньше или равна дате окончания");
    }
}
```

- [ ] **Step 2: Запустить тесты, убедиться что они проходят**

Run: `cd SpongeBot && dotnet test Admin/SpongeBot.Admin.Services.Tests --filter "FullyQualifiedName~GroupAssignmentEditModelValidatorTests" -v n 2>&1`
Expected: All tests PASS

- [ ] **Step 3: Commit**

```bash
git add SpongeBot/Admin/SpongeBot.Admin.Services/Validation/GroupAssignment/GroupAssignmentEditModelValidator.cs
git commit -m "feat: add GroupAssignmentEditModelValidator with entity existence, color format and date checks"
```

---

## Task 5: Full build + all tests verification

- [ ] **Step 1: Запустить полный билд и все тесты**

Run: `cd SpongeBot && dotnet test 2>&1`
Expected: All tests PASS, 0 failed

- [ ] **Step 2: Если есть ошибки — исправить и закоммитить**

---

## Замечания по реализации

### Почему нет отдельного Direction/Order валидатора

В issue #109 упомянута валидация `Direction` (после/перед). Однако текущие модели `GroupAssignmentCreateModel` и `GroupAssignmentEditModel` используют `int Order` (а не enum Direction). Логика позиционирования реализована в `GroupAssignmentService.ResolveOrder` — она принимает вычисленный `Order`. Валидатору достаточно проверить `GroupId`, `AssignmentId`, `Color`, `RateType` и даты. Значение `Order` не требует отдельной валидации, т.к. сервис сам вычисляет итоговый `Order` через алгоритм середины интервала.

### Почему проверка AssignmentId не нужна в EditModel

В модели редактирования (`GroupAssignmentEditModel`) поле `AssignmentId` не используется для смены привязки — сервисный метод `EditGroupAssignment` обновляет только `Color`, `RateType`, `StartDate`, `EndDate`. Поэтому валидировать `AssignmentId` в EditModel нет смысла — он не читается сервисом.

### Цвет — regex вместо длины

Для `Color` добавлена regex-проверка `^#[0-9A-Fa-f]{6}$` вместо простой проверки длины. Это гарантирует валидный HEX-формат (`#RRGGBB`), что согласуется с EF-конфигурацией `HasMaxLength(7)` и типичным использованием HTML-цветов.

### DI auto-registration

Оба валидатора реализуют `IAdminValidator` и находятся в сборке `SpongeBot.Admin.Services`. Они автоматически зарегистрируются в DI через `services.RegisterImplementationsOf<IAdminValidator>(validatorsAssembly, ServiceLifetime.Scoped)` в `ApiModule.cs`. Никаких изменений в DI-регистрации не требуется.

### Проверка существования сущностей

Валидаторы проверяют существование referenced-сущностей (Group, Assignment, GroupAssignment) через async-правила с `MustAsync`. Это аналогично существующему паттерну в `GroupCreateModelValidator`, который инжектит `IGroupReadRepository` для проверки уникальности имени. Read-репозитории фильтруют по `NotDeletedAt()`, поэтому soft-deleted сущности не будут найдены.
