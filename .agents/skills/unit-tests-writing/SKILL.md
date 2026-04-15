# Unit Tests Writing Helper

## Purpose
Помогает определить тип необходимых тестов и предоставляет ссылки на подробную документацию в папке `/LLM/`.

## Test Type Classification

### По namespace / имени класса

| Паттерн | Тип теста | Документация |
|---------|-----------|-------------|
| `*.Services.*` | Service tests | `LLM/service-tests.md` |
| `*.Repositories.*` | Repository tests | `LLM/repository-tests.md` |
| `*.Validation.*` / `*Validator` | Validator tests | `LLM/validator-tests.md` |
| `*.Web.Controllers.*` | Integration tests | `LLM/integration-tests.md` |

### По интерфейсу

| Интерфейс | Тип теста |
|-----------|-----------|
| `I*Service` | Service tests |
| `I*ReadRepository` / `I*WriteRepository` | Repository tests |
| `IAdminValidator` | Validator tests |

### По базовому классу и подходу

| Подход | Тип теста |
|--------|-----------|
| `SpongeBotContextInMemory` + реальные репозитории + `MapperConfiguration` | Service tests |
| `SpongeBotContextInMemory` + один репозиторий (без моков) | Repository tests |
| `SpongeBotContextInMemory` + `validator.TestValidateAsync()` | Validator tests |

### По используемым инструментам

| Инструмент | Тип теста |
|------------|-----------|
| `MapperConfiguration` + `ServiceProfile` | Service tests |
| `TestEntityProvider.Shared.Create<T>()` напрямую | Repository tests |
| `TestGeneratorFactory.Create()` + `TestValidateAsync()` | Validator tests |
| Реальные репозитории (без Moq) | Service или Repository tests |

> **Важно:** В SpongeBot **не используются моки** в service-тестах. Зависимости (репозитории) инстанцируются напрямую. Это ключевое отличие от некоторых других проектов.

## Next Steps

После определения типа теста обратитесь к соответствующему файлу документации в папке `/LLM/` для получения подробных инструкций, шаблонов и примеров:

| Тип теста | Файл |
|-----------|------|
| Service | [`LLM/service-tests.md`](../../LLM/service-tests.md) |
| Repository | [`LLM/repository-tests.md`](../../LLM/repository-tests.md) |
| Validator | [`LLM/validator-tests.md`](../../LLM/validator-tests.md) |
| Integration | [`LLM/integration-tests.md`](../../LLM/integration-tests.md) |
