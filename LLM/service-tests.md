# Service Testing Guideline для проекта SpongeBot

Данный документ описывает паттерны и лучшие практики написания service-тестов в проекте SpongeBot, основываясь на анализе существующих тестов в `Admin/SpongeBot.Admin.Services.Tests/`.

## Структура и организация

### Базовый класс
- Все классы service-тестов наследуются от `SpongeBotContextInMemory`
- Предоставляет in-memory базу данных для тестирования
- Пример: `public class GroupServiceTests : SpongeBotContextInMemory`

### Именование тестовых классов
- Тестовые классы именуются по паттерну `[ServiceName]Tests.cs` (например, `GroupServiceTests.cs`)
- Тесты размещаются в проекте `SpongeBot.Admin.Services.Tests/`
- Namespace: `NgSoftware.SpongeBot.Admin.Services.Tests`

### Setup теста
- Зависимости **не мокаются** — репозитории инстанцируются напрямую
- Сервисы инстанцируются с реальными зависимостями в конструкторе
- AutoMapper конфигурируется через `MapperConfiguration` + `ServiceProfile`
- `TestEntityProvider.Shared.Create<T>()` используется для создания тестовых сущностей

Пример паттерна setup:
```csharp
public GroupServiceTests()
{
    var expression = new MapperConfigurationExpression();
    expression.AddProfile<ServiceProfile>();

    var config = new MapperConfiguration(expression, NullLoggerFactory.Instance);
    var mapper = config.CreateMapper();
    groupService = new GroupService(
        new GroupReadRepository(Context),
        mapper,
        new GroupWriteRepository(WriterContext),
        UnitOfWork,
        new LearnerWriteRepository(WriterContext),
        new AssignmentReadRepository(Context),
        new LearnerReadRepository(Context));
}
```

## Паттерны тестовых методов

### Именование
- Тестовые методы следуют паттерну: `[MethodName]Should[ExpectedBehavior]`
- Позитивные случаи: `[MethodName]ShouldReturnValue()` или `[MethodName]ShouldCreate...()`
- Негативные случаи: `[MethodName]ShouldThrowExceptionBy...()` или `[MethodName]ShouldThrowValidationException...()`
- Примеры: `CreateAsyncShouldCreateGroup()`, `GetByIdAsyncShouldThrowExceptionByGroupId()`

### Структура теста (AAA Pattern)
Все тесты следуют паттерну Arrange-Act-Assert:

1. **Arrange**: Подготовка тестовых данных
2. **Act**: Выполнение тестируемого метода
3. **Assert**: Проверка результата через FluentAssertions

Пример:
```csharp
[Fact]
public async Task CreateAsyncShouldCreateGroup()
{
    // Arrange
    var testGroup = TestEntityProvider.Shared.Create<GroupCreateModel>(x =>
    {
        x.Learners = [
            new LearnerCreateModel { FirstName = "Василий", LastName = "Соболев" },
            new LearnerCreateModel { FirstName = "Сашко", LastName = "Соболев" }
        ];
    });

    // Act
    var result = await groupService.CreateAsync(testGroup, CancellationToken.None);

    // Assert
    result.TelegramChatId.Should().Be(testGroup.TelegramChatId);
    result.Name.Should().Be(testGroup.Name);
}
```

### Тестирование исключений
- Для ожидаемых исключений используйте `Should().ThrowAsync<ExceptionType>()`
- Основные типы исключений в SpongeBot:
  - `SpongeBotNotFoundException` — сущность не найдена
  - `SpongeBotValidationException` — ошибка валидации

Пример:
```csharp
[Fact]
public async Task GetByIdAsyncShouldThrowExceptionByGroupId()
{
    // Arrange
    var testGroup = TestEntityProvider.Shared.Create<Group>();
    await Context.AddRangeAsync(testGroup);
    await UnitOfWork.SaveChangesAsync();

    // Act
    var result = () => groupService.GetByIdAsync(0, CancellationToken.None);

    // Assert
    await result.Should().ThrowAsync<SpongeBotNotFoundException>();
}
```

## Зависимости

### Реальные репозитории (без моков)
- Service-тесты в SpongeBot используют **реальные реализации репозиториев**
- Репозитории инстанцируются напрямую: `new GroupReadRepository(Context)`
- `UnitOfWork` берётся из базового класса `SpongeBotContextInMemory`
- `WriterContext` — обёртка над `Context` для записи: `new TestWriterContext(Context, Context)`

### Контекст Entity Framework
- Тесты используют in-memory контекст из `SpongeBotContextInMemory`
- Сущности добавляются через `Context.AddRangeAsync()` и сохраняются `UnitOfWork.SaveChangesAsync()`
- Изменения проверяются запросами к контексту после выполнения метода

## Создание тестовых данных

### TestEntityProvider.Shared
- Основной способ создания тестовых сущностей
- Позволяет кастомизацию через lambda: `TestEntityProvider.Shared.Create<Group>(x => x.Name = "Test")`
- Обеспечивает консистентное создание валидных сущностей

## Паттерны assertions

### FluentAssertions
- Все assertions используют библиотеку FluentAssertions
- Цепочки для читаемости: `.Should().NotBeNull().And.BeEquivalentTo(...)`
- Коллекции: `.Should().HaveCount(2)` / `.Should().BeEmpty()` / `.Should().Contain(...)`
- Проверки на null: `.Should().BeNull()` / `.Should().NotBeNull()`

### Эквивалентность объектов
- Для сложных объектов используйте `BeEquivalentTo()` с опциями исключения:
```csharp
result.Should().BeEquivalentTo(testGroup, options =>
    options.ExcludingMissingMembers().Excluding(x => x.ExternalId));
```

## Типичные сценарии тестирования

### CRUD операции
- **Create**: Успешное создание + варианты с невалидными данными
- **Read**: Получение по ID, получение списков, фильтрация
- **Update**: Успешное обновление + ошибки (не найдено, валидация, дубликаты)
- **Delete**: Мягкое удаление (установка `DeletedAt`) + ошибки

### Обработка мягкого удаления
- Тесты проверяют, что мягко-удалённые сущности (`DeletedAt` установлен) не возвращаются
- Архивные сущности возвращаются только через специальные методы (`GetArchiveByIdAsync`, `GetAllArchiveAsync`)

### Краевые случаи
- Несуществующие ID (0 или случайные значения)
- Пустые коллекции
- Дублирующиеся имена/названия

## Ключевые принципы

1. **Изоляция**: Тесты фокусируются на одном методе сервиса
2. **Описательные имена**: Имена методов чётко указывают что тестируется и ожидаемый результат
3. **Arrange-Act-Assert**: Чёткое разделение фаз теста
4. **FluentAssertions**: Выразительные assertions
5. **Полнота покрытия**: Позитивные, негативные и краевые случаи
6. **Консистентность**: Одинаковая структура across разных тестовых файлов
7. **Реальные зависимости**: Репозитории не мокаются — используются реальные реализации
8. **XML-документация**: Все тестовые классы и методы включают XML-документацию на русском языке

## Правила XML-документации

### Документация класса
```csharp
/// <summary>
/// Тесты на сервис групп
/// </summary>
public class GroupServiceTests : SpongeBotContextInMemory
```

### Документация метода
```csharp
/// <summary>
/// GetByIdAsync должен выбросить ошибку о несуществующем Id группы
/// </summary>
[Fact]
public async Task GetByIdAsyncShouldThrowExceptionByGroupId()
```

- Описывает что конкретно проверяет тест
- Использует русский язык
- Соответствует именованию тестового метода
