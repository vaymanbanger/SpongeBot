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
        byte[] Picture "Изображение"
        int WorkDays "Дней на выполнение"
        string TelegramPresenter "Текст для Telegram"
        string Icon "Иконка"
        List<Guid> VerifierIds "ID верифаеров"
        DateTimeOffset DeletedAt "Дата удаления (soft delete)"
    }

    AddGroupRequest["AddGroupRequest(Запросы на добавление группы)"] {
        int Id PK "Уникальный идентификатор"
        string Name "Название (номер) группы"
        string Description "Описание"
        string Learners "Список студентов"
        long TelegramChatId "ID Telegram-чата"
        int LearnersCount "Количество студентов"
        DateTimeOffset DeletedAt "Дата удаления"
    }

    Group["Group(Группы)"] {
        int Id PK "Уникальный идентификатор"
        string Name "Название"
        string Description "Описание"
        long TelegramChatId "ID Telegram-чата"
        Guid ExternalId "Внешний уникальный ID"
        DateTimeOffset DeletedAt "Дата удаления"
    }

    Learner["Learner(Обучающиеся)"] {
        int Id PK "Уникальный идентификатор"
        string FirstName "Имя"
        string LastName "Фамилия"
        string Patronymic "Отчество"
        int GroupId FK "ID группы"
        DateTimeOffset DeletedAt "Дата удаления"
    }

    GroupAssignment["GroupAssignment(Задания в группе)"] {
        int Id PK "Уникальный идентификатор"
        int GroupId FK "ID группы"
        int AssignmentId FK "ID задания"
        int Order "Порядок в группе"
        string Color "Цвет для отображения"
        RateType RateType "Тип оценки"
        DateTime StartDate "Дата начала"
        DateTime EndDate "Дата окончания (дедлайн)"
        DateTimeOffset DeletedAt "Дата удаления"
    }

    AssignmentResult["AssignmentResult(Результаты заданий)"] {
        int Id PK "Уникальный идентификатор"
        int LearnerId FK "ID обучающегося"
        int GroupAssignmentId FK "ID задания в группе"
        float Rate "Оценка"
        string VerificationState "Состояние верификации"
        DateTimeOffset VerificationStartTime "Время начала проверки"
        DateTimeOffset VerificationEndTime "Время окончания проверки"
        DateTimeOffset DeletedAt "Дата удаления"
    }

    Learner }o--|| Group : "принадлежит"
    GroupAssignment }o--|| Assignment : "назначено"
    GroupAssignment }o--|| Group : "в группе"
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
