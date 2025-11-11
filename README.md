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