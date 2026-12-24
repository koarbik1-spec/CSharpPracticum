# База данных — Практикум SQL Server

Учебная база данных для практикума по Microsoft SQL Server.

## Файлы

- `init.sql` — скрипт создания базы данных `PracticeDB`, таблиц и тестовых данных (идемпотентный, пересоздаёт базу с нуля).
- `sql-notes.md` — выполненные задания 1–27 (SQL-запросы, результаты, выводы) и код для заданий 28–30 на C#.

## Как запустить

1. Открыть SQL Server Management Studio (SSMS) или Azure Data Studio.
2. Подключиться к локальному SQL Server.
3. Выполнить скрипт `init.sql`.
4. Убедиться, что база `PracticeDB` создана и содержит 4 таблицы: `Departments`, `Employees`, `Projects`, `EmployeeProjects`.

## Задания 28–30 (C# + SQL)

Для подключения из C# используется NuGet-пакет `Microsoft.Data.SqlClient`.

Строка подключения берётся из переменной окружения `PRACTICE_DB_CONNECTION`:

`Server=localhost;Database=PracticeDB;Trusted_Connection=True;TrustServerCertificate=True;`

В консольном приложении задания 28–30 доступны в главном меню: пункт **4. Базы данных — C# + SQL (задания 28–30)**.
