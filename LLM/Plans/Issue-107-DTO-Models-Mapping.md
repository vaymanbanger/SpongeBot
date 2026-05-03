# План реализации: DTO модели и маппинг (Задача #107)

**Основная задача:** [#91](https://git.ngsoftware.ru/ahatornn/GithubBotApp/issues/91) — Успеваемость ученика  
**Этап:** 2 из N  
**Дата:** 2026-05-02

---

## Анализ текущего состояния

### Уже существующие модели

| Модель | Путь | Статус |
|--------|------|--------|
| `GroupAssignmentData` | `Repositories.Contracts/Models/GradeSheet/` | ✅ Существует |
| `LearnerAssignmentResultData` | `Repositories.Contracts/Models/GradeSheet/` | ✅ Существует |
| `LearnerWithResultsData` | `Repositories.Contracts/Models/GradeSheet/` | ✅ Существует |
| `AssignmentGradeModel` | `Services.Contracts/Models/GradeSheet/` | ✅ Существует |
| `LearnerGradeModel` | `Services.Contracts/Models/GradeSheet/` | ✅ Существует |
| `GradeSheetModel` | `Services.Contracts/Models/GradeSheet/` | ✅ Существует |
| `AssignmentGradeViewModel` | `Web/Models/Assignment/` | ✅ Существует |
| `LearnerGradeViewModel` | `Web/Models/Learner/` | ✅ Существует |
| `GradeSheetViewModel` | `Web/Models/Group/` | ✅ Существует |

### Требуется создать

Задача #107 описывает модели для **управления заданиями в группе** (создание, редактирование, перемещение), а не для просмотра успеваемости. Это модели для CRUD-операций над `GroupAssignment`.

---

## Создаваемые модели

### 1. Repository Contracts (`SpongeBot.Admin.Repositories.Contracts/Models/GroupAssignment/`)

#### 1.1 `AvailableAssignmentData.cs`

Доступное задание для добавления в группу.

```csharp
namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.GroupAssignment;

/// <summary>
/// Доступное задание для добавления в группу
/// </summary>
public class AvailableAssignmentData
{
    /// <summary>
    /// Идентификатор задания
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название задания
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Описание задания
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Идентификаторы привязанных верификаторов
    /// </summary>
    public List<Guid> VerifierIds { get; set; } = [];
}
```

**Примечание:** Метод `GetAvailableAssignmentsAsync` уже существует в `IGroupAssignmentReadRepository` и возвращает `IReadOnlyCollection<Assignment>`. Необходимо либо:
- **Вариант A:** Изменить сигнатуру на возврат `AvailableAssignmentData` (потребуется обновление репозитория)
- **Вариант B:** Оставить `Assignment` entity, а маппинг сделать на уровне сервиса

**Рекомендуется Вариант A** — соответствует слоистой архитектуре (репозиторий возвращает DTO, не entity).

#### 1.2 `GroupAssignmentCreateModel.cs`

Модель создания связи задания с группой.

```csharp
namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.GroupAssignment;

/// <summary>
/// Модель создания назначения задания в группе
/// </summary>
public class GroupAssignmentCreateModel
{
    /// <summary>
    /// Идентификатор группы
    /// </summary>
    public int GroupId { get; set; }

    /// <summary>
    /// Идентификатор задания
    /// </summary>
    public int AssignmentId { get; set; }

    /// <summary>
    /// Цвет для отображения
    /// </summary>
    public string Color { get; set; } = string.Empty;

    /// <summary>
    /// Тип оценки
    /// </summary>
    public RateType RateType { get; set; }

    /// <summary>
    /// Дата начала задания в группе
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// Дата окончания задания в группе
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// Порядок задания в группе
    /// </summary>
    public int Order { get; set; }
}
```

#### 1.3 `GroupAssignmentEditModel.cs`

Модель редактирования связи задания с группой.

```csharp
namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.GroupAssignment;

/// <summary>
/// Модель редактирования назначения задания в группе
/// </summary>
public class GroupAssignmentEditModel
{
    /// <summary>
    /// Идентификатор назначения задания в группе
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Идентификатор задания
    /// </summary>
    public int AssignmentId { get; set; }

    /// <summary>
    /// Цвет для отображения
    /// </summary>
    public string Color { get; set; } = string.Empty;

    /// <summary>
    /// Тип оценки
    /// </summary>
    public RateType RateType { get; set; }

    /// <summary>
    /// Дата начала задания в группе
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// Дата окончания задания в группе
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// Порядок задания в группе
    /// </summary>
    public int Order { get; set; }
}
```

#### 1.4 `GroupAssignmentMoveModel.cs`

Модель перемещения задания в группе (изменение порядка).

```csharp
namespace NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.GroupAssignment;

/// <summary>
/// Модель перемещения назначения задания в группе
/// </summary>
public class GroupAssignmentMoveModel
{
    /// <summary>
    /// Идентификатор назначения задания в группе
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Новый порядок задания в группе
    /// </summary>
    public int NewOrder { get; set; }
}
```

---

### 2. Service Contracts (`SpongeBot.Admin.Services.Contracts/Models/GroupAssignment/`)

Сервисные модели зеркалят репозиторные, следуя паттерну проекта.

#### 2.1 `AvailableAssignmentModel.cs`

```csharp
namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment;

/// <summary>
/// Модель доступного задания для добавления в группу
/// </summary>
public class AvailableAssignmentModel
{
    /// <summary>
    /// Идентификатор задания
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название задания
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Описание задания
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Идентификаторы привязанных верификаторов
    /// </summary>
    public List<Guid> VerifierIds { get; set; } = [];
}
```

#### 2.2 `GroupAssignmentCreateModel.cs`

```csharp
namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment;

/// <summary>
/// Модель создания назначения задания в группе
/// </summary>
public class GroupAssignmentCreateModel
{
    /// <summary>
    /// Идентификатор группы
    /// </summary>
    public int GroupId { get; set; }

    /// <summary>
    /// Идентификатор задания
    /// </summary>
    public int AssignmentId { get; set; }

    /// <summary>
    /// Цвет для отображения
    /// </summary>
    public string Color { get; set; } = string.Empty;

    /// <summary>
    /// Тип оценки
    /// </summary>
    public RateType RateType { get; set; }

    /// <summary>
    /// Дата начала задания в группе
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// Дата окончания задания в группе
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// Порядок задания в группе
    /// </summary>
    public int Order { get; set; }
}
```

#### 2.3 `GroupAssignmentEditModel.cs`

```csharp
namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment;

/// <summary>
/// Модель редактирования назначения задания в группе
/// </summary>
public class GroupAssignmentEditModel
{
    /// <summary>
    /// Идентификатор назначения задания в группе
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Идентификатор задания
    /// </summary>
    public int AssignmentId { get; set; }

    /// <summary>
    /// Цвет для отображения
    /// </summary>
    public string Color { get; set; } = string.Empty;

    /// <summary>
    /// Тип оценки
    /// </summary>
    public RateType RateType { get; set; }

    /// <summary>
    /// Дата начала задания в группе
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// Дата окончания задания в группе
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// Порядок задания в группе
    /// </summary>
    public int Order { get; set; }
}
```

#### 2.4 `GroupAssignmentMoveModel.cs`

```csharp
namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment;

/// <summary>
/// Модель перемещения назначения задания в группе
/// </summary>
public class GroupAssignmentMoveModel
{
    /// <summary>
    /// Идентификатор назначения задания в группе
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Новый порядок задания в группе
    /// </summary>
    public int NewOrder { get; set; }
}
```

---

### 3. Web ViewModels (`SpongeBot.Admin.Web/Models/GroupAssignment/`)

#### 3.1 `AvailableAssignmentViewModel.cs`

```csharp
namespace NgSoftware.SpongeBot.Admin.Web.Models.GroupAssignment;

/// <summary>
/// Модель представления доступного задания для добавления в группу
/// </summary>
public class AvailableAssignmentViewModel
{
    /// <summary>
    /// Идентификатор задания
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название задания
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Описание задания
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Идентификаторы привязанных верификаторов
    /// </summary>
    public List<Guid> VerifierIds { get; set; } = [];
}
```

#### 3.2 `GroupAssignmentCreateViewModel.cs`

```csharp
using NgSoftware.SpongeBot.Admin.Entities;

namespace NgSoftware.SpongeBot.Admin.Web.Models.GroupAssignment;

/// <summary>
/// Модель представления создания назначения задания в группе
/// </summary>
public class GroupAssignmentCreateViewModel
{
    /// <summary>
    /// Идентификатор группы
    /// </summary>
    public int GroupId { get; set; }

    /// <summary>
    /// Идентификатор задания
    /// </summary>
    public int AssignmentId { get; set; }

    /// <summary>
    /// Цвет для отображения
    /// </summary>
    public string Color { get; set; } = string.Empty;

    /// <summary>
    /// Тип оценки
    /// </summary>
    public RateType RateType { get; set; }

    /// <summary>
    /// Дата начала задания в группе
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// Дата окончания задания в группе
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// Порядок задания в группе
    /// </summary>
    public int Order { get; set; }
}
```

#### 3.3 `GroupAssignmentEditViewModel.cs`

```csharp
using NgSoftware.SpongeBot.Admin.Entities;

namespace NgSoftware.SpongeBot.Admin.Web.Models.GroupAssignment;

/// <summary>
/// Модель представления редактирования назначения задания в группе
/// </summary>
public class GroupAssignmentEditViewModel
{
    /// <summary>
    /// Идентификатор назначения задания в группе
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Идентификатор задания
    /// </summary>
    public int AssignmentId { get; set; }

    /// <summary>
    /// Цвет для отображения
    /// </summary>
    public string Color { get; set; } = string.Empty;

    /// <summary>
    /// Тип оценки
    /// </summary>
    public RateType RateType { get; set; }

    /// <summary>
    /// Дата начала задания в группе
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// Дата окончания задания в группе
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// Порядок задания в группе
    /// </summary>
    public int Order { get; set; }
}
```

#### 3.4 `GroupAssignmentMoveViewModel.cs`

```csharp
namespace NgSoftware.SpongeBot.Admin.Web.Models.GroupAssignment;

/// <summary>
/// Модель представления перемещения назначения задания в группе
/// </summary>
public class GroupAssignmentMoveViewModel
{
    /// <summary>
    /// Идентификатор назначения задания в группе
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Новый порядок задания в группе
    /// </summary>
    public int NewOrder { get; set; }
}
```

---

## 4. AutoMapper конфигурация

### 4.1 ServiceProfile (`SpongeBot.Admin.Services/AutoMapper/ServiceProfile.cs`)

Добавить в конец существующего конструктора:

```csharp
// GroupAssignment mappings

// Entity -> Repository DTO
CreateMap<GroupAssignment, AvailableAssignmentData>(MemberList.Destination)
    .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.AssignmentId))
    .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Assignment!.Name))
    .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Assignment!.Description))
    .ForMember(dest => dest.VerifierIds, opt => opt.MapFrom(src => src.Assignment!.VerifierIds));

// Repository DTO -> Service Model
CreateMap<AvailableAssignmentData, AvailableAssignmentModel>(MemberList.Destination).ReverseMap();

CreateMap<GroupAssignmentCreateModel, NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.GroupAssignment.GroupAssignmentCreateModel>(MemberList.Destination).ReverseMap();
CreateMap<GroupAssignmentEditModel, NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.GroupAssignment.GroupAssignmentEditModel>(MemberList.Destination).ReverseMap();
CreateMap<GroupAssignmentMoveModel, NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.GroupAssignment.GroupAssignmentMoveModel>(MemberList.Destination).ReverseMap();

// Entity <-> Service Model
CreateMap<GroupAssignment, GroupAssignmentCreateModel>(MemberList.Source);
CreateMap<GroupAssignmentCreateModel, GroupAssignment>(MemberList.Source);
CreateMap<GroupAssignment, GroupAssignmentEditModel>(MemberList.Destination).ReverseMap();
```

**Примечание:** Для `AvailableAssignmentData` маппинг из `GroupAssignment` требует Include `Assignment` навигационного свойства. Это должно учитываться в репозитории.

### 4.2 MvcProfile (`SpongeBot.Admin.Web/AutoMapper/MvcProfile.cs`)

Добавить в конец существующего конструктора:

```csharp
// GroupAssignment mappings
CreateMap<AvailableAssignmentModel, AvailableAssignmentViewModel>(MemberList.Destination).ReverseMap();
CreateMap<GroupAssignmentCreateViewModel, GroupAssignmentCreateModel>(MemberList.Destination).ReverseMap();
CreateMap<GroupAssignmentEditViewModel, GroupAssignmentEditModel>(MemberList.Destination).ReverseMap();
CreateMap<GroupAssignmentMoveViewModel, GroupAssignmentMoveModel>(MemberList.Destination).ReverseMap();
```

---

## 5. Изменения в существующих файлах

### 5.1 `IGroupAssignmentReadRepository.cs`

Изменить сигнатуру метода:

```csharp
// Было:
Task<IReadOnlyCollection<Assignment>> GetAvailableAssignmentsAsync(int groupId, CancellationToken cancellationToken);

// Стало:
Task<IReadOnlyCollection<AvailableAssignmentData>> GetAvailableAssignmentsAsync(int groupId, CancellationToken cancellationToken);
```

### 5.2 `GroupAssignmentReadRepository.cs`

Обновить реализацию `GetAvailableAssignmentsAsync` для возврата `AvailableAssignmentData` вместо `Assignment`.

### 5.3 `ServiceProfile.cs`

Добавить маппинги GroupAssignment (см. раздел 4.1).

### 5.4 `MvcProfile.cs`

Добавить маппинги GroupAssignment (см. раздел 4.2).

---

## 6. Структура файлов

```
SpongeBot/Admin/
├── SpongeBot.Admin.Repositories.Contracts/
│   └── Models/
│       └── GroupAssignment/
│           ├── AvailableAssignmentData.cs        [НОВЫЙ]
│           ├── GroupAssignmentCreateModel.cs     [НОВЫЙ]
│           ├── GroupAssignmentEditModel.cs       [НОВЫЙ]
│           └── GroupAssignmentMoveModel.cs       [НОВЫЙ]
├── SpongeBot.Admin.Services.Contracts/
│   └── Models/
│       └── GroupAssignment/
│           ├── AvailableAssignmentModel.cs       [НОВЫЙ]
│           ├── GroupAssignmentCreateModel.cs     [НОВЫЙ]
│           ├── GroupAssignmentEditModel.cs       [НОВЫЙ]
│           └── GroupAssignmentMoveModel.cs       [НОВЫЙ]
├── SpongeBot.Admin.Web/
│   └── Models/
│       └── GroupAssignment/
│           ├── AvailableAssignmentViewModel.cs   [НОВЫЙ]
│           ├── GroupAssignmentCreateViewModel.cs [НОВЫЙ]
│           ├── GroupAssignmentEditViewModel.cs   [НОВЫЙ]
│           └── GroupAssignmentMoveViewModel.cs   [НОВЫЙ]
├── SpongeBot.Admin.Services/
│   └── AutoMapper/
│       └── ServiceProfile.cs                     [ИЗМЕНЕНИЕ]
├── SpongeBot.Admin.Repositories/
│   └── ReadRepositories/
│       └── GroupAssignmentReadRepository.cs      [ИЗМЕНЕНИЕ]
└── SpongeBot.Admin.Repositories.Contracts/
    └── ReadRepositories/
        └── IGroupAssignmentReadRepository.cs     [ИЗМЕНЕНИЕ]
```

---

## 7. Порядок выполнения

1. **Создать Repository Contract модели** (4 файла)
2. **Создать Service Contract модели** (4 файла)
3. **Создать Web ViewModels** (4 файла)
4. **Обновить `IGroupAssignmentReadRepository`** — изменить сигнатуру `GetAvailableAssignmentsAsync`
5. **Обновить `GroupAssignmentReadRepository`** — реализовать возврат `AvailableAssignmentData`
6. **Обновить `ServiceProfile`** — добавить маппинги
7. **Обновить `MvcProfile`** — добавить маппинги
8. **Сборка и тесты** — `dotnet build && dotnet test`

---

## 8. Соглашения

- **Пространства имён:** `NgSoftware.SpongeBot.Admin.<Layer>.Models.GroupAssignment`
- **XML-документация:** на всех классах и свойствах (на русском языке)
- **Строки:** `= string.Empty` по умолчанию
- **Коллекции:** `= []` (C# 12 collection expressions)
- **Enums:** `RateType` из `NgSoftware.SpongeBot.Admin.Entities`
- **AutoMapper:** `MemberList.Destination`, `.ReverseMap()` где применимо
- **Именование:** суффиксы `Data` (repo), `Model` (service), `ViewModel` (web)
