---
name: pr-description-generator
description: Генерирует описание для Pull Request в формате markdown на основе анализа diff-изменений проекта SpongeBot.
triggers:
  - "описание PR"
  - "PR description"
  - "проанализируй PR"
  - "сгенерируй описание"
  - "generate PR description"
---

# PR Description Generator

## Overview
Генерирует описание для Pull Request в формате markdown на основе анализа diff-изменений. Предназначено для заполнения поля "Описание" в PR проекта SpongeBot.

## When to Use
- Пользователь просит проанализировать PR и сгенерировать описание
- Нужно заполнить поле "Описание" в Pull Request
- Требуется оценить impact и критичность изменений

## Core Pattern

### Шаг 1: Анализ изменений
Проанализируй предоставленный diff и определи:
- Какие файлы изменены
- Какая бизнес-логика затронута (студенты, группы, задания, Telegram-бот)
- Какие архитектурные слои изменены

### Шаг 2: Определение типа изменений

| Признак | Тип |
|---------|-----|
| >5 файлов, core business logic | Высокая критичность |
| 3-5 файлов, несколько слоев | Средняя критичность |
| 1-2 файла, точечные изменения | Низкая критичность |

### Шаг 3: Генерация описания
Сгенерируй описание в следующем формате:

```markdown
## 🎯 Задача
[Описание бизнес-задачи в 1-2 предложения]

## 🔄 Флоу
[Примерный пользовательский флоу для достижения цели]
[Если рефакторинг или hotfix: "N/A — рефакторинг/hotfix"]

## 🏗️ Затронутые слои
- [Список архитектурных слоев]

## ⚠️ Ломающие изменения
[Да/Нет + пояснение]

## 🔴 Критичность
[Высокая/Средняя/Низкая]
```

### Критерии критичности

| Уровень | Описание |
|---------|----------|
| 🔴 **Высокая** | >5 файлов, затрагивает core business logic, ломает совместимость |
| 🟡 **Средняя** | 3-5 файлов, затрагивает несколько слоев, без breaking changes |
| 🟢 **Низкая** | 1-2 файла, точечные изменения, рефакторинг, документация |

## Архитектура проекта SpongeBot

При анализе PR используй следующие слои:

### DataAccess — слой доступа к данным (EF Core)
| Проект | Описание |
|--------|----------|
| `SpongeBot.Context` | Основной DbContext |
| `SpongeBot.Context.Contracts` | Контракты контекста (IUnitOfWork, IDbWriterContext) |
| `SpongeBot.Context.Entities.Contracts` | Контракты сущностей (ISoftDeletable, IAuditable) |
| `SpongeBot.Context.EntityFrameworkCore` | EF Core конфигурация, миграции |
| `SpongeBot.Context.Tests` | Тесты контекста (SpongeBotContextInMemory) |

### Common — общие компоненты
| Проект | Описание |
|--------|----------|
| `SpongeBot.Common.Core` | Ядро общих компонентов |
| `SpongeBot.Common.Core.Contracts` | Контракты ядра |
| `SpongeBot.Common.Repositories` | Базовые репозитории |
| `SpongeBot.Common.Repositories.Contracts` | Контракты базовых репозиториев |
| `SpongeBot.Common.Mvc` | Общие MVC компоненты |

### Admin — административный модуль
| Проект | Описание |
|--------|----------|
| `SpongeBot.Admin.Entities` | Доменные сущности (Groups, Learners, Assignments) |
| `SpongeBot.Admin.Entities.Configurations` | EF Core конфигурации сущностей |
| `SpongeBot.Admin.Repositories` | Реализация репозиториев |
| `SpongeBot.Admin.Repositories.Contracts` | Контракты репозиториев (I*ReadRepository, I*WriteRepository) |
| `SpongeBot.Admin.Repositories.Tests` | Тесты репозиториев |
| `SpongeBot.Admin.Services` | Бизнес-логика сервисов |
| `SpongeBot.Admin.Services.Contracts` | Контракты сервисов (I*Service) |
| `SpongeBot.Admin.Services.Tests` | Тесты сервисов |
| `SpongeBot.Admin.Verifiers` | Валидаторы (FluentValidation) |
| `SpongeBot.Admin.Verifiers.Contracts` | Контракты валидаторов |
| `SpongeBot.Admin.Web` | Веб-интерфейс администрирования, контроллеры |

### Тестовые проекты
- **Repository-тесты** (`*.Repositories.Tests`) — реальные репозитории + in-memory EF Core
- **Service-тесты** (`*.Services.Tests`) — реальные сервисы + in-memory EF Core
- **Context-тесты** (`SpongeBot.Context.Tests`) — тестирование DbContext
- **Базовый класс**: `SpongeBotContextInMemory`
- **Данные**: `TestEntityProvider.Shared.Create<T>()`

### Доменные сущности
| Сущность | Описание |
|----------|----------|
| **Groups** | Группы студентов |
| **Learners** | Студенты/обучающиеся |
| **Assignments** | Задания |
| **AddGroupRequest** | Запросы на добавление группы |

## Ограничения
- Не гадай бизнес-логику, если она не очевидна из diff
- Используй emoji в каждом заголовке раздела
- Пиши дружелюбным, доступным языком
- Все 5 разделов обязательны (кроме Флоу, если N/A)

## Quick Reference

| Раздел | Заголовок | Обязательно |
|--------|-----------|-------------|
| Задача | 🎯 Задача | Да |
| Флоу | 🔄 Флоу | Да (N/A для рефакторинга) |
| Слои | 🏗️ Затронутые слои | Да |
| Ломающие | ⚠️ Ломающие изменения | Да |
| Критичность | 🔴 Критичность | Да |

## Common Mistakes

| Ошибка | Описание |
|--------|----------|
| Пропуск разделов | Все 5 пунктов должны быть в описании |
| Неверная критичность | Ориентируйся на реальный impact изменений |
| Технический жаргон | Пиши понятно для всех уровней разработчиков |
| Гадание логики | Если непонятно, напиши "Недостаточно данных" |
