# GithubBotApp

Приложение для github

## Схема базы данных
```mermaid
erDiagram
    Assignment["Assignment(Задания)"] {
        int Id PK "Уникальный идентификатор"
        string Name "Название"
        string Description "Описание"
        string Checklist "Список требований"
        binary Picture "Изображение"
        int WorkDays "Дней на выполнение"
        string TelegramPresenter "Текст для Telegram"
        string Icon "Иконка"
        string VerifierIds "ID верифаеров (JSON)"
        datetime DeletedAt "Дата удаления (soft delete)"
    }

    AddGroupRequest["AddGroupRequest(Запросы на добавление группы)"] {
        int Id PK "Уникальный идентификатор"
        string Name "Название (номер) группы"
        string Description "Описание"
        string Learners "Список студентов"
        bigint TelegramChatId "ID Telegram-чата"
        int LearnersCount "Количество студентов"
        datetime DeletedAt "Дата удаления"
    }

    Group["Group(Группы)"] {
        int Id PK "Уникальный идентификатор"
        string Name "Название"
        string Description "Описание"
        bigint TelegramChatId "ID Telegram-чата"
        string ExternalId "Внешний уникальный ID"
        datetime DeletedAt "Дата удаления"
    }

    Learner["Learner(Обучающиеся)"] {
        int Id PK "Уникальный идентификатор"
        string FirstName "Имя"
        string LastName "Фамилия"
        string Patronymic "Отчество"
        int GroupId FK "ID группы"
        datetime DeletedAt "Дата удаления"
    }

    RateType["RateType(Типы оценок)"] {
        int Id PK "ID (0=Binary, 1=FivePointScale)"
        string Name "Название"
        string Description "Описание"
    }

    GroupAssignment["GroupAssignment(Задания в группе)"] {
        int Id PK "Уникальный идентификатор"
        int GroupId FK "ID группы"
        int AssignmentId FK "ID задания"
        int Order "Порядок в группе"
        string Color "Цвет для отображения"
        int RateTypeId FK "ID типа оценки"
        datetime StartDate "Дата начала"
        datetime EndDate "Дата окончания (дедлайн)"
        datetime DeletedAt "Дата удаления"
    }

    AssignmentResult["AssignmentResult(Результаты заданий)"] {
        int Id PK "Уникальный идентификатор"
        int LearnerId FK "ID обучающегося"
        int GroupAssignmentId FK "ID задания в группе"
        float Rate "Оценка"
        string VerificationState "Состояние верификации"
        datetime VerificationStartTime "Время начала проверки"
        datetime VerificationEndTime "Время окончания проверки"
        datetime DeletedAt "Дата удаления"
    }

    Learner }o--|| Group : "принадлежит"
    GroupAssignment }o--|| Assignment : "назначено"
    GroupAssignment }o--|| Group : "в группе"
    GroupAssignment }o--|| RateType : "тип оценки"
    AssignmentResult }o--|| Learner : "выполнил"
    AssignmentResult }o--|| GroupAssignment : "по заданию"
```

### Настройки Git у разработчиков

Если вы работаете в команде или с `Git`, лучше использовать `lf` в репозитории, а настройки `Git` (`core.autocrlf`) позволят Windows-разработчикам автоматически получать `crlf` при `checkout` и конвертировать обратно при `commit`:

```bash
# Для Windows-разработчиков:
git config --global core.autocrlf true

# Для Linux/macOS:
git config --global core.autocrlf input
```
