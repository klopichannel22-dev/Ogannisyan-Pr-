# libCompEmp

Учебный проект по дисциплине «Поддержка и тестирование программных модулей».
Платформа: **.NET 10.0 / C#**.

## Структура

- `src/libCompEmp/` — библиотека (Company, Employee, DTO, ApplicationContext, CEFactory, Repository)
- `src/CEConsole/` — консольное приложение
- `tests/libCompEmp.Tests/` — тесты xUnit

## Запуск

```bash
dotnet build
dotnet test
dotnet run --project src/CEConsole
```

## Отчёт

- Архитектура:三层 — модели, фабрика+контекст, репозиторий, UI.
- Фабрика `CEFactory` отвечает за создание с автоматической генерацией ID и добавлением в контекст.
- `Repository` делегирует создание фабрике, выполняет CRUD.
- `ApplicationContext` хранит `ObservableCollection<Company>`.
- Тесты покрывают компании, сотрудников и интеграционные сценарии (включая удаление компании со связанными сотрудниками).
