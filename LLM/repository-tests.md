# Repository Testing Guideline для проекта SpongeBot

Данный документ описывает паттерны и лучшие практики написания repository-тестов в проекте SpongeBot, основываясь на анализе существующих тестов в `Admin/SpongeBot.Admin.Repositories.Tests/`.

## Структура и организация

### Базовый класс
- Все классы repository-тестов наследуются от `SpongeBotContextInMemory`
- Предоставляет in-memory базу данных для тестирования
- Пример: `public class GroupReadRepositoryTests : SpongeBotContextInMemory`

### Именование тестовых классов
- Тестовые классы именуются по паттерну `[RepositoryName]Tests.cs` (например, `GroupReadRepositoryTests.cs`)
- Тесты размещаются в проекте `SpongeBot.Admin.Repositories.Tests/`
- Namespace: `NgSoftware.SpongeBot.Admin.Repositories.Tests`

### Setup теста
- Репозиторий инстанцируется напрямую с тестовым контекстом
- Не используются моки — только реальная реализация репозитория
- `TestEntityProvider.Shared.Create<T>()` для создания тестовых сущностей

Пример паттерна setup:
```csharp
public GroupReadRepositoryTests()
{
    groupReadRepository = new GroupReadRepository(Context);
}
```

## Паттерны тестовых методов

### Именование
- Тестовые методы следуют описательному паттерну: `[MethodName]Should[ExpectedBehavior]` или `[MethodName][Condition]`
- Позитивные случаи: `[MethodName]ShouldReturnValue()` или `[MethodName]ReturnValues()`
- Негативные случаи: `[MethodName]ShouldBeNull()` или `[MethodName]ShouldReturnEmpty()`
- Примеры: `GetByIdAsyncShouldReturnValue()`, `GetByNameShouldReturnEmpty()`

### Структура теста (AAA Pattern)
Все тесты следуют паттерну Arrange-Act-Assert:

1. **Arrange**: Подготовка тестовых данных в in-memory базе
2. **Act**: Выполнение метода репозитория
3. **Assert**: Проверка результата через FluentAssertions

Пример:
```csharp
[Fact]
public async Task GetByIdAsyncShouldReturnValue()
{
    // Arrange
    var externalId = Guid.NewGuid();
    var group1 = TestEntityProvider.Shared.Create<Group>(x => x.ExternalId = externalId);
    Context.AddRange(group1);
    await UnitOfWork.SaveChangesAsync();

    // Act
    var result = await groupReadRepository.GetByIdAsync(group1.Id, CancellationToken.None);

    // Assert
    result.Should().BeEquivalentTo(group1, TableModelEquivalencyOpts);
}
```

## Зависимости

### Реальный репозиторий
- Repository-тесты используют **реальную реализацию репозитория** с in-memory контекстом
- Не мокаются никакие зависимости
- Репозиторий инстанцируется напрямую: `new GroupReadRepository(Context)`

### Контекст Entity Framework
- In-memory контекст из `SpongeBotContextInMemory`
- Сущности добавляются через `Context.AddRange()` / `Context.AddRangeAsync()`
- Сохранение через `UnitOfWork.SaveChangesAsync()`
- Изменения проверяются через LINQ-запросы к контексту

## Создание тестовых данных

### TestEntityProvider.Shared
- Основной способ создания сущностей
- Кастомизация через lambda: `TestEntityProvider.Shared.Create<Group>(x => x.Name = "ИП-22-3")`
- Обеспечивает валидные сущности с дефолтными значениями

## Паттерны assertions

### FluentAssertions
- Цепочки: `.Should().BeEquivalentTo(...)` с опциями
- Коллекции: `.Should().HaveCount(2)` / `.Should().BeEmpty()` / `.Should().Contain(x => x.Name == "...")`
- Null-проверки: `.Should().BeNull()` / `.Should().NotBeNull()`

### Эквивалентность объектов с опциями
Для repository-тестов часто настраиваются специальные опции эквивалентности, исключающие навигационные свойства:

```csharp
private static EquivalencyAssertionOptions<Group> TableModelEquivalencyOpts(
    EquivalencyAssertionOptions<Group> opts) => opts
        .WithStrictOrdering()
        .Excluding(x => x.GroupAssignments);

// Использование:
result.Should().BeEquivalentTo(group1, TableModelEquivalencyOpts);
```

## Типичные сценарии тестирования

### Read операции
- **GetById**: Успешное получение + null для несуществующего ID
- **GetByName**: Получение по имени/фильтру + null при отсутствии совпадений
- **GetAll**: Получение коллекции + пустая коллекция при отсутствии данных
- **GetByGroupNameOrSurname**: Поиск по имени группы или фамилии ученика

### Обработка мягкого удаления
- Тесты проверяют, что мягко-удалённые сущности (`DeletedAt` установлен) **не возвращаются** обычными методами
- Архивные сущности возвращаются только через специальные методы (`GetAllArchiveAsync`, `GetByIdWithDeletedAsync`)
- Тестируются оба сценария: активные сущности не возвращаются архивными методами и наоборот

Пример:
```csharp
[Fact]
public async Task GetAllActiveAsyncShouldReturnValues()
{
    // Arrange
    var group1 = TestEntityProvider.Shared.Create<Group>();
    var group2 = TestEntityProvider.Shared.Create<Group>(x => x.DeletedAt = DateTimeOffset.UtcNow);
    var group3 = TestEntityProvider.Shared.Create<Group>();
    Context.AddRange(group1, group2, group3);
    await UnitOfWork.SaveChangesAsync();

    // Act
    var result = await groupReadRepository.GetAllActiveAsync(CancellationToken.None);

    // Assert
    result.Should().HaveCount(2);
    result.Should().Contain(g => g.Id != group2.Id);
}
```

### Краевые случаи
- Несуществующие ID (0)
- Пустые результаты
- Связанные сущности (группа + ученики)

## Ключевые принципы

1. **Реальные реализации**: Репозиторий тестируется с реальной реализацией, не с моком
2. **Описательные имена**: Имена методов чётко указывают что тестируется
3. **Arrange-Act-Assert**: Чёткое разделение фаз
4. **FluentAssertions**: Выразительные assertions
5. **Мягкое удаление**: Полное покрытие сценариев soft-delete
6. **Консистентность**: Одинаковая структура across файлов
7. **TableModelEquivalencyOpts**: Настроенные опции эквивалентности для исключения навигационных свойств
8. **XML-документация**: Все классы и методы документируются на русском

## Правила XML-документации

### Документация класса
```csharp
/// <summary>
/// Тесты на <see cref="GroupReadRepository"/>
/// </summary>
public class GroupReadRepositoryTests : SpongeBotContextInMemory
```

### Документация метода
```csharp
/// <summary>
/// Получение запросов по названию группы должно возвращать значение
/// </summary>
[Fact]
public async Task GetByNameReturnValues()
```

- Описывает что конкретно проверяет тест
- Использует русский язык
- Соответствует именованию тестового метода
