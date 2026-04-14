# Validator Testing Guideline для проекта SpongeBot

Данный документ описывает паттерны и лучшие практики написания тестов для FluentValidation валидаторов в проекте SpongeBot, основываясь на анализе существующих тестов в `Admin/SpongeBot.Admin.Services.Tests/ValidatorTests/`.

## Структура и организация

### Базовый класс
- Все классы validator-тестов наследуются от `SpongeBotContextInMemory`
- In-memory контекст необходим для валидаторов, которые используют репозитории (например, проверка уникальности имени)
- Пример: `public class GroupCreateModelValidatorTests : SpongeBotContextInMemory`

### Именование тестовых классов
- Тестовые классы именуются по паттерну `[ValidatorName]ValidatorTests.cs`
- Размещаются в `SpongeBot.Admin.Services.Tests/ValidatorTests/[Category]/`
- Namespace: `NgSoftware.SpongeBot.Admin.Services.Tests.ValidatorTests.[Category]`

### Setup теста
- Валидатор инстанцируется с реальными зависимостями (репозиториями)
- `TestGeneratorFactory.Create()` или `TestEntityProvider.Shared.Create<T>()` для создания моделей
- Настраиваются пресеты для моделей

Пример паттерна setup:
```csharp
public GroupCreateModelValidatorTests()
{
    validator = new(new GroupReadRepository(Context));
    entityProvider = TestGeneratorFactory.Create();
    entityProvider.AddPreset<GroupCreateModel>(x => x.Learners =
        [
            new LearnerCreateModel
            {
                FirstName = "Мага",
                LastName = "Абдулгаджиев"
            }
        ]);
}
```

## Паттерны тестовых методов

### Именование
- Тестовые методы следуют паттерну: `ValidationShould[Behavior]` или `ValidationShouldThrowFor[Condition]`
- Позитивные случаи: `ValidationShouldWork()`
- Негативные случаи: `ValidationShouldThrowForEmptyName()`, `ValidationShouldThrowForLongName()`
- Примеры: `ValidationShouldWork()`, `ValidationShouldThrowForExistingName()`

### Структура теста (AAA Pattern)
Все тесты следуют паттерну Arrange-Act-Assert:

1. **Arrange**: Подготовка модели (валидной или невалидной)
2. **Act**: Вызов `validator.TestValidateAsync(model)` — метод из `FluentValidation.TestHelper`
3. **Assert**: Проверка ошибок валидации

Пример позитивного теста:
```csharp
[Fact]
public async Task ValidationShouldWork()
{
    // Arrange
    var model = entityProvider.Create<GroupCreateModel>();

    // Act
    var result = await validator.TestValidateAsync(model);

    // Assert
    result.ShouldNotHaveAnyValidationErrors();
}
```

Пример негативного теста:
```csharp
[Fact]
public async Task ValidationShouldThrowForExistingName()
{
    // Arrange
    var existing = entityProvider.Create<Entities.Group>();
    Context.AddRange(existing);
    await UnitOfWork.SaveChangesAsync();
    var model = entityProvider.Create<GroupCreateModel>(x => x.Name = existing.Name);

    // Act
    var result = await validator.TestValidateAsync(model);

    // Assert
    result.ShouldHaveValidationErrorFor(x => x.Name);
}
```

## Зависимости

### Реальные репозитории
- Валидаторы используют **реальные репозитории** для проверок (например, проверка уникальности)
- Репозитории инстанцируются напрямую: `new GroupReadRepository(Context)`
- In-memory контекст позволяет сохранять и проверять данные

### FluentValidation.TestHelper
- Ключевой инструмент: расширение `TestValidateAsync()` из `FluentValidation.TestHelper`
- Возвращает `TestValidationResult<T>` с методами assertions

## Создание тестовых данных

### TestGeneratorFactory
- Основной фабрика для validator-тестов: `TestGeneratorFactory.Create()`
- Позволяет настраивать пресеты через `AddPreset<T>()`

### TestEntityProvider.Shared
- Альтернативный способ: `TestEntityProvider.Shared.Create<T>()`
- Кастомизация через lambda

## Паттерны assertions

### FluentValidation.TestHelper assertions
- **Позитивные**: `result.ShouldNotHaveAnyValidationErrors()`
- **Негативные**: `result.ShouldHaveValidationErrorFor(x => x.PropertyName)`
- Проверка конкретного свойства: `ShouldHaveValidationErrorFor(x => x.Name)`

### FluentAssertions (дополнительно)
- При необходимости используются стандартные assertions FluentAssertions
- Например, проверка состояния сущностей в базе после валидации

## Типичные сценарии тестирования

### Успешная валидация
- Валидная модель проходит без ошибок
- `ValidationShouldWork()` — базовый тест

### Валидация обязательных полей
- Пустые значения: `ValidationShouldThrowForEmptyName()`
- Нулевые значения

### Валидация длины
- Превышение максимальной длины: `ValidationShouldThrowForLongName()`
- Используются константы из `EntityConstants`: `new string('a', EntityConstants.ShortLength + 1)`

### Валидация уникальности
- Дублирующиеся значения: `ValidationShouldThrowForExistingName()`
- Требуется сохранение существующей сущности в базу

### Валидация коллекций
- Валидация элементов коллекции (например, список учеников)
- Проверка вложенных свойств: `ValidationShouldThrowForEmptyNameOrLastName()`

## Примеры валидаторов в SpongeBot

| Валидатор | Проверяет |
|-----------|-----------|
| `GroupCreateModelValidator` | Уникальность имени группы, длина полей, валидность списка учеников |
| `GroupModelValidator` | Валидация модели редактирования группы |
| `AddGroupRequestModelValidator` | Валидация запроса на добавление группы |
| `LearnerCreateModelValidator` | Валидация данных ученика |

## Ключевые принципы

1. **In-memory контекст**: Валидаторы с репозиториями требуют базу для проверок уникальности
2. **TestValidateAsync**: Основной инструмент тестирования FluentValidation
3. **Описательные имена**: Имена методов указывают условие и ожидаемый результат
4. **Arrange-Act-Assert**: Чёткое разделение фаз
5. **EntityConstants**: Использование констант проекта для длин полей
6. **XML-документация**: Все классы и методы документируются на русском

## Правила XML-документации

### Документация класса
```csharp
/// <summary>
/// Тесты на валидатор <see cref="GroupCreateModelValidator"/>
/// </summary>
public class GroupCreateModelValidatorTests : SpongeBotContextInMemory
```

### Документация метода
```csharp
/// <summary>
/// Валидация должна возвращать ошибку для пустого названия группы
/// </summary>
[Fact]
public async Task ValidationShouldThrowForEmptyName()
```

- Описывает что конкретно проверяет тест
- Использует русский язык
- Соответствует именованию тестового метода
