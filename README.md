PracticeTaskManager (WPF + EF Core + SQLite)

Автономное desktop-приложение для управления задачами пользователей (CRUD).

Функциональность

Создание, просмотр, редактирование и удаление задач (CRUD)

Поиск по названию/описанию

Фильтрация по статусу (New / InProgress / Done)

Пагинация списка задач

Технологии

WPF (.NET)

Entity Framework Core

SQLite

MVVM (CommunityToolkit.Mvvm)

Serilog (текстовые и структурированные логи)

xUnit (модульные тесты)

Запуск приложения

Откройте решение PracticeTaskManager.sln в Visual Studio.

Убедитесь, что проект PracticeTaskManager.UI выбран как Startup Project.

Запустите приложение (F5).

База данных

Данные хранятся в SQLite. Миграции EF Core включены в проект.

Запуск тестов

Из корня решения выполните:

dotnet test
