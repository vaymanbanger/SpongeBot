# GithubBotApp

Приложение для github

## Схема базы данных
```mermaid
erDiagram
    Assignment["Assignment(Задания)"] {
        int Id PK "Уникальный идентификатор задания"
        string Name "Название задания"
        string Description "Описание задания"
        string Checklist "Список требований к заданию"
        byte[] Picture "Изображение задания"
        int WorkDays "Количество дней на выполнение задания"
        string TelegramPresenter "Специфичный для Telegram текст, презентующий задание"
    }

    AddGroupRequest["AddGroupRequest(Запрос на добавление группы)"] {
        int Id PK "Уникальный идентификатор запроса"
        string Name "Название новой группы"
        string Description "Описание новой группы"
        string Learners "Список обучающихся"
        long TelegramChatId "Идентификатор Telegram-чата"
    }

    Groups["Groups(Группы)"] {
        int Id PK "Уникальный идентификатор группы"
        string Name "Название группы"
        string Description "Описание группы"
        long TelegramChatId "Идентификатор Telegram-чата группы"
    }

    Learners }o--|| Groups : "принадлежит"
    Learners["Learners(Обучающиеся)"] {
        int Id PK "Уникальный идентификатор обучающегося"
        string FirstName "Имя"
        string LastName "Фамилия"
        string Patronymic "Отчество"
        int GroupId FK "Внешний ключ: идентификатор группы"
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
