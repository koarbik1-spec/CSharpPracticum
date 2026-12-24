# SQL notes

> Учебная БД: PracticeDB. Скрипт создания — `init.sql`.
> Все запросы выполнялись в SSMS.

## Task 01 — Создание базы и таблиц

### Запрос
```sql
SELECT name FROM sys.tables
WHERE name IN ('Departments','Employees','Projects','EmployeeProjects');
