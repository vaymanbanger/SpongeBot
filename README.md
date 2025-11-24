# GithubBotApp

Приложение для github

## Схема базы данных
```mermaid
erDiagram
    Assignments {
        int Id PK "auto-increments"
        string Name
        string Description
        string Checklist
        byte[] Picture
        int WorkDays
        string TelegramPresenter
    }
    
    AddGroupRequest {
        int Id PK "auto-increments"
        string Name
        string Description
        string Learners
        long TelegramChatId
    }

    Groups {
        int Id PK "auto-increments"
        string Name
        string Description
        long TelegramChatId
    }

    Learners }o--|| Groups : is
    Learners {
        int Id PK "auto-increments"
        string FirstName
        string LastName
        string Patronymic
        int GroupId FK
    }
```

### Настройки Git у разработчиков

Если вы работаете в команде или с `Git`, лучше использовать `lf` в репозитории, а настройки `Git` (`core.autocrlf`) позволят Windows-разработчикам автоматически получать `crlf` при `checkout` и конвертировать обратно при `commit`:

```bash
# Для Windows-разработчиков:
git config --global core.autocrlf true

# Для Linux/macOS:
git config --global core.autocrlf input
```
