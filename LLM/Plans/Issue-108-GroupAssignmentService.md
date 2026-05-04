# План реализации: Сервисный слой GroupAssignmentService (Задача #108)

**Основная задача:** [#91](https://git.ngsoftware.ru/ahatornn/GithubBotApp/issues/91) — Успеваемость ученика
**Предыдущий этап:** [#107](https://git.ngsoftware.ru/ahatornn/GithubBotApp/issues/107) — DTO модели и маппинг (завершён)
**Этап:** 3 из N
**Дата:** 2026-05-02
**Статус:** ✅ Реализовано (коммит `70b7b00`)

---

## Контекст

Задача #108 требует создания `GroupAssignmentService` с интерфейсом `IGroupAssignmentService`. Сервис обеспечивает CRUD-операции над назначениями заданий в группы.

### Подход к упорядочиванию

Используется **только поле `Order`** — без дополнительных `NeighborAssignmentId` и `Direction`. Клиент передаёт желаемый `Order`, а сервис обрабатывает коллизии.

**Алгоритм:**

1. **Нет коллизии** (элемента с указанным `Order` не существует) → записать как есть
2. **Коллизия** (элемент с указанным `Order` существует) → redistribution — растащить конфликтующие элементы по доступному диапазону

Начальные значения `Order` кратны `1_000` (например: 1000, 2000, 3000...). Это даёт пространство для midpoint-вставок без перемещения других элементов:
- Между 5000 и 6000 → вставить 5500 (никого не двигаем)
- Если 5500 занято → redistribution по диапазону [5000, 6000]

### Redistribution при коллизии

```
Вход: order = 5500, но элемент с Order 5500 уже существует

1. Найти границы диапазона:
   - prev = ближайший элемент с Order < 5500 (например, 5000)
   - next = ближайший элемент с Order > 5500 (например, 6000)
   - Если prev/next не найдены — использовать крайние дефолтные значения
2. Собрать все элементы в диапазоне (prev, next), включая коллизионный
3. Всего элементов = существующие + 1 новый
4. step = (next - prev) / (total + 1)
5. Перераспределить: prev + step, prev + 2*step, ..., prev + total*step
6. Обновить Order у существующих элементов
7. Присвоить новый Order новому элементу
```

**Пример:** Элементы 5000, 5500, 6000 + новый элемент с order=5500:
- Диапазон: 5000–6000
- Всего с новым: 4 элемента
- step = 1000 / 4 = 250
- Новые позиции: 5250, 5500, 5750, 6000

**Расширение диапазона:** Если `(next - prev) / (total + 1) < MIN_GAP` (например, 10), расширяем границы — ищем более широкие prev/next за пределами текущего диапазона — и перераспределяем крупнее.

---

## Анализ текущего состояния

### Уже существует (из задачи #107)

| Компонент | Путь | Статус |
|-----------|------|--------|
| `GroupAssignmentCreateModel` (Service) | `Services.Contracts/Models/GroupAssignment/` | ✅ Существует, `Order` на месте |
| `GroupAssignmentEditModel` (Service) | `Services.Contracts/Models/GroupAssignment/` | ✅ Существует, `Order` на месте |
| `GroupAssignmentMoveModel` (Service) | `Services.Contracts/Models/GroupAssignment/` | ✅ Существует, `NewOrder` на месте |
| `GroupAssignmentCreateModel` (Repo) | `Repositories.Contracts/Models/GroupAssignment/` | ✅ Существует (не используется сервисом) |
| `GroupAssignmentEditModel` (Repo) | `Repositories.Contracts/Models/GroupAssignment/` | ✅ Существует (не используется сервисом) |
| `GroupAssignmentMoveModel` (Repo) | `Repositories.Contracts/Models/GroupAssignment/` | ✅ Существует (не используется сервисом) |
| `IGroupAssignmentReadRepository` | `Repositories.Contracts/ReadRepositories/` | ✅ Существует |
| `IGroupAssignmentWriteRepository` | `Repositories.Contracts/WriteRepositories/` | ✅ Существует |
| `GroupAssignmentReadRepository` | `Repositories/ReadRepositories/` | ✅ Существует |
| `GroupAssignmentWriteRepository` | `Repositories/WriteRepositories/` | ✅ Существует |
| AutoMapper профили | `Services/AutoMapper/ServiceProfile.cs` | ✅ Есть маппинги |
| `GroupAssignment` entity | `Entities/GroupAssignment.cs` | ✅ Существует |

### Требуется создать/изменить

| Компонент | Действие |
|-----------|----------|
| `IGroupAssignmentService` | **Создать** — интерфейс сервисного слоя |
| `GroupAssignmentService` | **Создать** — реализация сервиса |
| `GroupAssignmentServiceTests` | **Создать** — юнит-тесты |
| `IGroupAssignmentReadRepository` | **Изменить** — `GetByGroupIdAsync` возвращает `IReadOnlyCollection<GroupAssignment>` (entity вместо DTO) |
| `GroupAssignmentReadRepository` | **Изменить** — убрать проекцию `ToGroupAssignmentDataProjection`, добавить `.Include(x => x.Assignment)` |
| `ServiceProfile` | **Изменить** — маппинг `GroupAssignment → AssignmentGradeModel` вместо `GroupAssignmentData → AssignmentGradeModel` |

**НЕ требуется:**
- ~~`Direction` enum~~ — не нужен, работаем через `Order`
- ~~Изменение сервисных DTO~~ — модели из #107 с `Order`/`NewOrder` остаются как есть
- ~~Новый метод `GetOrderedByGroupIdAsync`~~ — сервис использует существующий `GetByGroupIdAsync`

---

## 1. Интерфейс IGroupAssignmentService

**Файл:** `SpongeBot/Admin/SpongeBot.Admin.Services.Contracts/IGroupAssignmentService.cs`

```csharp
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment;

namespace NgSoftware.SpongeBot.Admin.Services.Contracts;

/// <summary>
/// Сервис управления назначениями заданий в группы
/// </summary>
public interface IGroupAssignmentService
{
    /// <summary>
    /// Добавить задание в группу
    /// </summary>
    Task AddGroupAssignment(GroupAssignmentCreateModel model, CancellationToken cancellationToken);

    /// <summary>
    /// Редактировать задание группы
    /// </summary>
    Task EditGroupAssignment(GroupAssignmentEditModel model, CancellationToken cancellationToken);

    /// <summary>
    /// Переместить задание по ведомости
    /// </summary>
    Task MoveAssignment(GroupAssignmentMoveModel model, CancellationToken cancellationToken);

    /// <summary>
    /// Удалить задание из группы (мягкое удаление)
    /// </summary>
    Task DeleteGroupAssignment(int groupAssignmentId, CancellationToken cancellationToken);
}
```

---

## 2. Реализация GroupAssignmentService

**Файл:** `SpongeBot/Admin/SpongeBot.Admin.Services/GroupAssignmentService.cs`

### Зависимости (конструктор)

```csharp
public class GroupAssignmentService : IGroupAssignmentService, IAdminServicesAnchor
{
    private readonly IGroupAssignmentReadRepository groupAssignmentReadRepository;
    private readonly IGroupAssignmentWriteRepository groupAssignmentWriteRepository;
    private readonly IGroupReadRepository groupReadRepository;
    private readonly IAssignmentReadRepository assignmentReadRepository;
    private readonly IMapper mapper;
    private readonly IUnitOfWork unitOfWork;
}
```

### Константа

```csharp
private const int DefaultStep = 1_000_000;
private const int MinGap = 10;
```

### Приватный метод: ResolveOrder

Основной метод обработки коллизий Order. Вызывается при Add и Move.

```
Вход: groupId, desiredOrder
Выход: finalOrder (int), а также побочный эффект — обновление Order у существующих элементов

1. Получить все GroupAssignment для группы, не удалённые, отсортированные по Order
2. Если ни у одного элемента Order != desiredOrder → вернуть desiredOrder (нет коллизии)
3. Коллизия:
   a. Найти prev = ближайший элемент с Order < desiredOrder
      - Если нет → prev = 0
   b. Найти next = ближайший элемент с Order > desiredOrder
      - Если нет → next = prev + DefaultStep * (totalItems + 1)
   c. Собрать все элементы в диапазоне [prev, next] (включая граничные)
   d. Всего с новым элементом = items.Count + 1
   e. step = (next - prev) / (totalWithNew)
   f. Если step < MinGap:
      - Расширить диапазон: искать более широкие prev/next
      - Пересчитать step
   g. Присвоить новые Order всем элементам диапазона
   h. Вернуть Order для нового элемента
```

### Метод AddGroupAssignment

```
1. Валидация: Group существует (groupReadRepository)
2. Валидация: Assignment существует (assignmentReadRepository)
3. Валидация: Assignment ещё не добавлен в группу
   (groupAssignmentReadRepository.GetByGroupIdAsync — проверить AssignmentId)
4. Если model.Order <= 0:
   - Если список пуст → Order = DefaultStep
   - Иначе → Order = last.Order + DefaultStep
5. Иначе:
   - Вызвать ResolveOrder(groupId, model.Order) → получить finalOrder
6. Создать entity:
   var entity = mapper.Map<GroupAssignment>(model);
   entity.Order = finalOrder;
7. Вызвать writeRepository.Add(entity)
8. Вызвать unitOfWork.SaveChangesAsync()
```

### Метод EditGroupAssignment

```
1. Получить GroupAssignment по Id (OrThrowIfNull)
2. Обновить поля entity: Color, RateType, StartDate, EndDate
   (AssignmentId не меняется — для этого используется Delete + Add)
3. Вызвать writeRepository.Update()
4. Вызвать unitOfWork.SaveChangesAsync()
```

**Примечание:** Перемещение (изменение Order) выделено в отдельный метод `MoveAssignment`. `EditGroupAssignment` обновляет только свойства, не позицию.

### Метод MoveAssignment

```
1. Получить GroupAssignment по Id (OrThrowIfNull)
2. Вызвать ResolveOrder(entity.GroupId, model.NewOrder) → получить finalOrder
3. Обновить entity.Order = finalOrder
4. Вызвать writeRepository.Update()
5. Вызвать unitOfWork.SaveChangesAsync()
```

### Метод DeleteGroupAssignment

```
1. Получить GroupAssignment по Id (OrThrowIfNull)
2. Вызвать writeRepository.Delete() (мягкое удаление — BaseWriteRepository ставит DeletedAt)
3. Вызвать unitOfWork.SaveChangesAsync()
```

---

## 3. Изменения в IGroupAssignmentReadRepository

Метод `GetByGroupIdAsync` изменён — вместо возврата DTO (`GroupAssignmentData`) возвращает entity (`GroupAssignment`). Это позволяет сервису напрямую работать с entity для расчёта Order и redistribution, а также упрощает маппинг.

```csharp
/// <summary>
/// Получить все задания группы (entity), отсортированные по Order
/// </summary>
Task<IReadOnlyCollection<GroupAssignment>> GetByGroupIdAsync(int groupId, CancellationToken cancellationToken);
```

### Реализация в GroupAssignmentReadRepository

```csharp
Task<IReadOnlyCollection<GroupAssignment>> IGroupAssignmentReadRepository.GetByGroupIdAsync(
    int groupId, CancellationToken cancellationToken)
    => reader.Read<GroupAssignment>()
        .NotDeletedAt()
        .Include(x => x.Assignment)
        .Where(x => x.GroupId == groupId)
        .OrderBy(x => x.Order)
        .ToReadOnlyCollectionAsync(cancellationToken);
```

**Удалено:** Проекция `ToGroupAssignmentDataProjection` больше не нужна — репозиторий возвращает entity с подключённым `Assignment` через `.Include()`.

---

## 4. AutoMapper — изменения

Сервис маппит service-модели напрямую в entity, минуя repo-модели. Repo-модели существуют, но сервисом не используются.

### Изменённый маппинг

Маппинг `GroupAssignmentData → AssignmentGradeModel` заменён на `GroupAssignment → AssignmentGradeModel`, так как репозиторий больше не возвращает `GroupAssignmentData`:

```csharp
CreateMap<GroupAssignment, AssignmentGradeModel>(MemberList.Destination)
    .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.AssignmentId))
    .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Assignment!.Name));
```

### Существующие маппинги без изменений

- `GroupAssignmentCreateModel` (service) → `GroupAssignment` (entity) — поле `Order` присутствует
- `GroupAssignmentEditModel` (service) → `GroupAssignment` (entity) — поле `Order` присутствует
- Service ↔ Repo маппинги из #107 — не используются сервисом, но сохранены для потенциального использования в других слоях

Сервис вручную устанавливает `Order` после маппинга (взамен переданного клиентом, если была коллизия).

---

## 5. Структура файлов

### Новые файлы

```
SpongeBot/Admin/
├── SpongeBot.Admin.Services/
│   └── GroupAssignmentService.cs                       [НОВЫЙ]
├── SpongeBot.Admin.Services.Contracts/
│   └── IGroupAssignmentService.cs                      [НОВЫЙ]
├── SpongeBot.Admin.Services.Tests/
│   └── GroupAssignmentServiceTests.cs                  [НОВЫЙ]
```

### Изменяемые файлы

```
SpongeBot/Admin/
├── SpongeBot.Admin.Repositories.Contracts/
│   └── ReadRepositories/
│       └── IGroupAssignmentReadRepository.cs           [ИЗМЕНЕНИЕ — GetByGroupIdAsync возвращает entity]
├── SpongeBot.Admin.Repositories/
│   └── ReadRepositories/
│       └── GroupAssignmentReadRepository.cs            [ИЗМЕНЕНИЕ — убрать проекцию, добавить Include]
├── SpongeBot.Admin.Services/
│   └── AutoMapper/ServiceProfile.cs                    [ИЗМЕНЕНИЕ — GroupAssignment → AssignmentGradeModel]
```

### Без изменений

```
SpongeBot/Admin/
├── SpongeBot.Admin.Entities/                           — Direction enum НЕ создаётся
├── SpongeBot.Admin.Services.Contracts/Models/          — DTO остаются как есть (с Order)
```

---

## 6. Юнит-тесты

**Файл:** `SpongeBot/Admin/SpongeBot.Admin.Services.Tests/GroupAssignmentServiceTests.cs`

Наследует `SpongeBotContextInMemory`. Использует реальные репозитории (без Moq). Конструктор по паттерну `AssignmentServiceTests`.

### Тест-кейсы

#### AddGroupAssignment

| # | Тест | Описание |
|---|------|----------|
| 1 | `AddGroupAssignment_ShouldWork_WhenListEmpty` | Пустой список → Order = 1_000_000 |
| 2 | `AddGroupAssignment_ShouldWork_WhenOrderIsUnique` | Уникальный Order → без redistribution |
| 3 | `AddGroupAssignment_ShouldRedistribute_WhenOrderCollision` | Коллизия Order → redistribution в диапазоне |
| 4 | `AddGroupAssignment_ShouldExpandRange_WhenGapTooSmall` | Диапазон слишком мал → расширение и redistribution |
| 5 | `AddGroupAssignment_ShouldAssignDefault_WhenOrderZero` | Order = 0 → автоматически в конец |
| 6 | `AddGroupAssignment_ShouldThrow_WhenGroupNotFound` | Несуществующая группа → исключение |
| 7 | `AddGroupAssignment_ShouldThrow_WhenAssignmentNotFound` | Несуществующее задание → исключение |
| 8 | `AddGroupAssignment_ShouldThrow_WhenAlreadyInGroup` | Повторное добавление задания → исключение |

#### EditGroupAssignment

| # | Тест | Описание |
|---|------|----------|
| 9 | `EditGroupAssignment_ShouldUpdateFields` | Обновление Color, RateType, дат |
| 10 | `EditGroupAssignment_ShouldThrow_WhenNotFound` | Несуществующий GroupAssignment → исключение |

#### MoveAssignment

| # | Тест | Описание |
|---|------|----------|
| 11 | `MoveAssignment_ShouldWork_WhenNoCollision` | Уникальный NewOrder → прямая установка |
| 12 | `MoveAssignment_ShouldRedistribute_WhenCollision` | Коллизия → redistribution |
| 13 | `MoveAssignment_ShouldThrow_WhenNotFound` | Несуществующий → исключение |

#### DeleteGroupAssignment

| # | Тест | Описание |
|---|------|----------|
| 14 | `DeleteGroupAssignment_ShouldWork` | Мягкое удаление (DeletedAt проставляется) |
| 15 | `DeleteGroupAssignment_ShouldThrow_WhenNotFound` | Несуществующий → исключение |

---

## 7. Порядок выполнения

1. **Обновить `IGroupAssignmentReadRepository`** — изменить `GetByGroupIdAsync` для возврата entity
2. **Обновить `GroupAssignmentReadRepository`** — убрать проекцию, добавить `.Include(x => x.Assignment)`
3. **Обновить `ServiceProfile`** — заменить маппинг `GroupAssignmentData` на `GroupAssignment`
4. **Создать `IGroupAssignmentService`** — интерфейс с 4 методами
5. **Создать `GroupAssignmentService`** — реализация с алгоритмом ResolveOrder
6. **Создать `GroupAssignmentServiceTests`** — юнит-тесты (15 тест-кейсов)
7. **Сборка и тесты** — `cd SpongeBot && dotnet build && dotnet test`

---

## 8. Преимущества подхода (только Order)

- **Меньше кода** — не нужны `Direction` enum, новые поля в DTO, обновления маппингов
- **Существующие DTO не меняются** — модели из #107 полностью подходят
- **Гибкость** — клиент контролирует позицию напрямую, сервер обрабатывает коллизии
- **Прозрачность** — Order хранится в БД как есть, легко отладить
- **Нет новых сущностей** — не нужно создавать enum, менять контракты

## 9. Риски

### Исчерпание integer-пространства

Теоретически при длительной цепочке midpoint-вставок в одном диапазоне шаг может стать < `MinGap`. Алгоритм расширения диапазона решает это, но в экстремальных случаях может потребоваться полная перенумерация (reindex) всей группы.

**Оценка:** При начальном шаге 1_000_000 и `MinGap = 10` — более 17 итераций midpoint в одном диапазоне до необходимости расширения. Для школьных ведомостей это маловероятно.

### Обновление нескольких элементов при redistribution

При коллизии обновляются Order у существующих элементов (UPDATE в БД). Это extra-нагрузка, но:
- Обновляется только видимая часть диапазона (обычно 2–5 элементов)
- Школьная ведомость — не high-load система
- Альтернатива (shift-right всех элементов справа) ещё хуже по производительности
