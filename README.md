# GithubBotApp

Приложение для github

## Схема базы данных
```mermaid
erDiagram
    Assignment["Assignment"] {
        int Id PK
        string Name UK
        string Description
        binary Picture
        int WorkDays
        string TelegramPresenter
        string Checklist
        string Icon
        string VerifierIds
    }

    AddGroupRequest["AddGroupRequest"] {
        int Id PK
        string Name UK
        string Description
        string Learners
        bigint TelegramChatId
        int LearnersCount
    }

    Group["Group"] {
        int Id PK
        string Name
        string Description
        bigint TelegramChatId
        guid ExternalId UK
    }

    Learner["Learner"] {
        int Id PK
        string FirstName
        string LastName
        string Patronymic
        int GroupId FK
    }

    GroupAssignment["GroupAssignment"] {
        int Id PK
        int GroupId FK
        int AssignmentId FK
        int Order
        string Color
        int RateType
        datetime StartDate
        datetime EndDate
        string UniqueIndex "GroupId, AssignmentId"
    }

    AssignmentResult["AssignmentResult"] {
        int Id PK
        int LearnerId FK
        int GroupAssignmentId FK
        float Rate
        string VerificationState
        datetime VerificationStartTime
        datetime VerificationEndTime
    }

    Learner ||--o{ Group : "belongs_to"
    GroupAssignment }o--|| Assignment : "assigned_to"
    GroupAssignment }o--|| Group : "in_group"
    AssignmentResult }o--|| Learner : "performed_by"
    AssignmentResult }o--|| GroupAssignment : "for_assignment"
```

### Настройки Git у разработчиков

Если вы работаете в команде или с `Git`, лучше использовать `lf` в репозитории, а настройки `Git` (`core.autocrlf`) позволят Windows-разработчикам автоматически получать `crlf` при `checkout` и конвертировать обратно при `commit`:

```bash
# Для Windows-разработчиков:
git config --global core.autocrlf true

# Для Linux/macOS:
git config --global core.autocrlf input
```
