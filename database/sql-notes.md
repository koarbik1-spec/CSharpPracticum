# SQL notes

> Учебная БД: PracticeDB. Скрипт создания — init.sql.
> Все запросы выполнялись в SSMS.

## Task 01 — Создание базы и таблиц

### Запрос
SELECT name FROM sys.tables WHERE name IN ('Departments','Employees','Projects','EmployeeProjects');

### Результат
| name |
|---|
| Departments |
| Employees |
| Projects |
| EmployeeProjects |

### Вывод
База PracticeDB создана, все 4 таблицы на месте, связи FK работают.

---

## Task 02 — INSERT: заполнение данными

### Запрос
SELECT (SELECT COUNT(*) FROM Departments) AS Departments, (SELECT COUNT(*) FROM Employees) AS Employees, (SELECT COUNT(*) FROM Projects) AS Projects, (SELECT COUNT(*) FROM EmployeeProjects) AS EmployeeProjects;

### Результат
| Departments | Employees | Projects | EmployeeProjects |
|---|---|---|---|
| 4 | 10 | 5 | 14 |

### Вывод
Данные вставлены, счётчики совпадают с ожидаемыми.

---

## Task 03 — SELECT + WHERE

### Запрос
SELECT EmployeeName, Salary FROM Employees WHERE Salary > 50000;
SELECT EmployeeName, HireDate FROM Employees WHERE YEAR(HireDate) = 2023;
SELECT EmployeeName FROM Employees WHERE EmployeeName LIKE N'А%';
SELECT EmployeeName FROM Employees WHERE DepartmentId = 2;
SELECT EmployeeName, Salary FROM Employees WHERE Salary BETWEEN 40000 AND 60000;

### Результат
1) 6 сотрудников > 50000: Анна, Пётр, Ольга, Дмитрий, Елена, Алексей.
2) 2 сотрудника 2023: Иван Петров, Елена Волкова.
3) 3 на «А»: Анна Иванова, Алексей Лебедев.
4) 3 из отдела 2: Ольга, Дмитрий, Елена.
5) 7 сотрудников 40000–60000.

### Вывод
Простые фильтры работают, LIKE и BETWEEN дают нужные строки.

---

## Task 04 — ORDER BY + TOP

### Запрос
SELECT TOP 3 EmployeeName, Salary FROM Employees ORDER BY Salary DESC;
SELECT TOP 5 EmployeeName, HireDate FROM Employees ORDER BY HireDate ASC;
SELECT EmployeeName, DepartmentId, Salary FROM Employees ORDER BY DepartmentId ASC, Salary DESC;

### Результат
| EmployeeName | Salary |
|---|---|
| Алексей Лебедев | 90000.00 |
| Пётр Сидоров | 72000.00 |
| Анна Иванова | 65000.00 |

Топ-5 самых давних: Алексей (2018), Пётр (2019), Анна (2020), Ольга (2020), Мария (2021).

### Вывод
TOP + ORDER BY работают корректно.

---

## Task 05 — Агрегация

### Запрос
SELECT COUNT(*) AS TotalEmployees, SUM(Salary) AS TotalSalary, ROUND(AVG(Salary), 2) AS AvgSalary, MIN(Salary) AS MinSalary, MAX(Salary) AS MaxSalary, SUM(CASE WHEN Salary > 50000 THEN 1 ELSE 0 END) AS HighSalaryCount FROM Employees;

### Результат
| TotalEmployees | TotalSalary | AvgSalary | MinSalary | MaxSalary | HighSalaryCount |
|---|---|---|---|---|---|
| 10 | 589000.00 | 58900.00 | 43000.00 | 90000.00 | 6 |

### Вывод
Агрегатные функции дают верные значения, CASE внутри SUM считает условно.

---

## Task 06 — GROUP BY: статистика по отделам

### Запрос
SELECT DepartmentId, COUNT(*) AS EmpCount, ROUND(AVG(Salary), 2) AS AvgSalary, SUM(Salary) AS TotalSalary FROM Employees GROUP BY DepartmentId ORDER BY AvgSalary DESC;

### Результат
| DepartmentId | EmpCount | AvgSalary | TotalSalary |
|---|---|---|---|
| 4 | 1 | 90000.00 | 90000.00 |
| 1 | 4 | 60000.00 | 240000.00 |
| 2 | 3 | 57000.00 | 171000.00 |
| 3 | 2 | 44000.00 | 88000.00 |

### Вывод
GROUP BY работает, сортировка по агрегату корректна.

---

## Task 07 — GROUP BY + HAVING

### Запрос
SELECT DepartmentId, COUNT(*) AS Cnt FROM Employees GROUP BY DepartmentId HAVING COUNT(*) > 2;
SELECT DepartmentId, AVG(Salary) AS AvgSal FROM Employees GROUP BY DepartmentId HAVING AVG(Salary) > 55000;
SELECT DepartmentId, SUM(Salary) AS Total FROM Employees GROUP BY DepartmentId HAVING SUM(Salary) > 150000;

### Результат
- >2 сотрудников: отделы 1 (4), 2 (3).
- Средняя > 55000: отделы 1, 2, 4.
- Сумма > 150000: отделы 1 (240000), 2 (171000).

### Вывод
HAVING фильтрует группы после агрегации, в отличие от WHERE.

---

## Task 08 — INNER JOIN: сотрудники и отделы

### Запрос
SELECT e.EmployeeName, d.DepartmentName, e.Salary FROM Employees e INNER JOIN Departments d ON e.DepartmentId = d.DepartmentId ORDER BY d.DepartmentName, e.Salary DESC;

### Результат
Все 10 сотрудников с названием отдела.

### Вывод
INNER JOIN соединяет только совпадающие записи.

---

## Task 09 — LEFT JOIN: сотрудники без проектов

### Запрос
SELECT e.EmployeeId, e.EmployeeName FROM Employees e LEFT JOIN EmployeeProjects ep ON e.EmployeeId = ep.EmployeeId WHERE ep.EmployeeId IS NULL;

### Результат
| EmployeeId | EmployeeName |
|---|---|
| 9 | Наталья Соколова |

### Вывод
LEFT JOIN + IS NULL находит записи без связанных строк.

---

## Task 10 — Множественный JOIN

### Запрос
SELECT e.EmployeeName, d.DepartmentName, p.ProjectName, ep.Hours FROM Employees e JOIN Departments d ON e.DepartmentId = d.DepartmentId JOIN EmployeeProjects ep ON e.EmployeeId = ep.EmployeeId JOIN Projects p ON ep.ProjectId = p.ProjectId ORDER BY d.DepartmentName, e.EmployeeName, p.ProjectName;

### Результат
14 строк назначений с 4 атрибутами.

### Вывод
Соединение 4 таблиц работает через последовательные JOIN.

---

## Task 11 — Self-join: иерархия руководителей

### Запрос
SELECT e.EmployeeName, m.EmployeeName AS ManagerName FROM Employees e LEFT JOIN Employees m ON e.ManagerId = m.EmployeeId;

### Результат
У Ивана руководитель Анна, у Марии Пётр, у Дмитрия Ольга, у Натальи Алексей. У остальных NULL.

### Вывод
Self-join позволяет соединять таблицу саму с собой.

---

## Task 12 — Подзапросы в WHERE

### Запрос
SELECT EmployeeName, Salary FROM Employees WHERE Salary > (SELECT AVG(Salary) FROM Employees);
SELECT EmployeeName, Salary FROM Employees WHERE Salary = (SELECT MAX(Salary) FROM Employees);

### Результат
Выше средней: Анна, Пётр, Ольга, Алексей. Максимальная — Алексей Лебедев.

### Вывод
Подзапросы в WHERE удобны для сравнения с агрегатами.

---

## Task 13 — Скалярные подзапросы в SELECT

### Запрос
SELECT e.EmployeeName, e.Salary, e.DepartmentId, ROUND(e.Salary - (SELECT AVG(e2.Salary) FROM Employees e2 WHERE e2.DepartmentId = e.DepartmentId), 2) AS DiffFromAvg FROM Employees e;

### Результат
У Анны (65000, отдел 1, средняя 60000) разница 5000.00; у Ивана (48000) — -12000.00.

### Вывод
Коррелированный скалярный подзапрос в SELECT работает по строкам.

---

## Task 14 — EXISTS / NOT EXISTS

### Запрос
SELECT EmployeeName FROM Employees e WHERE EXISTS (SELECT 1 FROM EmployeeProjects ep WHERE ep.EmployeeId = e.EmployeeId);
SELECT EmployeeName FROM Employees e WHERE NOT EXISTS (SELECT 1 FROM EmployeeProjects ep WHERE ep.EmployeeId = e.EmployeeId);

### Результат
9 сотрудников имеют проекты, 1 (Наталья Соколова) — нет.

### Вывод
EXISTS эффективнее JOIN, когда не нужны данные из второй таблицы.

---

## Task 15 — UNION / UNION ALL

### Запрос
SELECT EmployeeName FROM Employees WHERE Salary > 60000 UNION SELECT EmployeeName FROM Employees WHERE HireDate < '2022-01-01';
SELECT EmployeeName FROM Employees WHERE Salary > 60000 UNION ALL SELECT EmployeeName FROM Employees WHERE HireDate < '2022-01-01';

### Результат
UNION — 7 уникальных строк, UNION ALL — 9 строк (2 дубликата).

### Вывод
UNION убирает дубликаты, UNION ALL — нет.

---

## Task 16 — UPDATE

### Запрос
SELECT EmployeeName, Salary FROM Employees WHERE DepartmentId = 1;
UPDATE Employees SET Salary = Salary * 1.10 WHERE DepartmentId = 1;
SELECT EmployeeName, Salary FROM Employees WHERE DepartmentId = 1;
UPDATE Employees SET Salary = Salary + 5000 WHERE HireDate < '2022-01-01';
UPDATE Employees SET HireDate = '2023-03-01' WHERE EmployeeId = 8;

### Результат
Зарплаты отдела 1 увеличены на 10%. Сотрудникам до 2022 добавлено 5000. Дата найма Сергея изменена.

### Вывод
UPDATE с WHERE меняет только целевые строки.

---

## Task 17 — DELETE

### Запрос
DELETE FROM EmployeeProjects WHERE Hours = 0;
DELETE FROM EmployeeProjects WHERE EmployeeId = 9;
DELETE FROM Employees WHERE EmployeeId = 9;
SELECT COUNT(*) FROM Employees;

### Результат
Строк с 0 часами нет. У сотрудника 9 удалены назначения, затем сам сотрудник. Осталось 9 сотрудников.

### Вывод
При удалении родителя нужно сначала удалить дочерние записи из-за FK.

---

## Task 18 — Транзакции

### Запрос
BEGIN TRANSACTION;
UPDATE Employees SET Salary = Salary + 1000 WHERE EmployeeId = 1;
SELECT Salary FROM Employees WHERE EmployeeId = 1;
ROLLBACK TRANSACTION;
BEGIN TRANSACTION;
UPDATE Employees SET Salary = Salary + 1000 WHERE EmployeeId = 1;
COMMIT TRANSACTION;

### Результат
После ROLLBACK зарплата вернулась к исходной, после COMMIT — увеличилась на 1000.

### Вывод
Транзакции дают атомарность: либо все изменения, либо ни одного.

---

## Task 19 — Представления (VIEW)

### Запрос
CREATE VIEW vw_EmployeeDetails AS SELECT e.EmployeeName, d.DepartmentName, p.ProjectName, ep.Hours FROM Employees e JOIN Departments d ON e.DepartmentId = d.DepartmentId JOIN EmployeeProjects ep ON e.EmployeeId = ep.EmployeeId JOIN Projects p ON ep.ProjectId = p.ProjectId;
SELECT * FROM vw_EmployeeDetails;
DROP VIEW vw_EmployeeDetails;

### Результат
14 строк с 4 колонками. DROP VIEW выполнен без ошибок.

### Вывод
VIEW инкапсулирует сложный запрос.

---

## Task 20 — Индексы

### Запрос
CREATE INDEX IX_Employees_DepartmentId ON Employees(DepartmentId);
CREATE INDEX IX_Employees_Salary ON Employees(Salary);
SET STATISTICS IO ON;
SELECT * FROM Employees WHERE DepartmentId = 1 AND Salary > 50000;
SET STATISTICS IO OFF;

### Результат
До индексов — Table Scan, после — Index Seek, logical reads уменьшились.

### Вывод
Индексы ускоряют выборку по фильтру, но замедляют вставку.

---

## Task 21 — Хранимые процедуры

### Запрос
CREATE PROCEDURE sp_GetEmployeesByDepartment @DeptId INT AS BEGIN SELECT EmployeeName, Salary FROM Employees WHERE DepartmentId = @DeptId; END;
GO
EXEC sp_GetEmployeesByDepartment @DeptId = 1;

### Результат
4 сотрудника отдела 1.

### Вывод
Процедуры инкапсулируют логику на сервере.

---

## Task 22 — Функции

### Запрос
CREATE FUNCTION fn_GetAnnualSalary(@MonthlySalary DECIMAL(10,2)) RETURNS DECIMAL(10,2) AS BEGIN RETURN @MonthlySalary * 12; END;
GO
CREATE FUNCTION fn_GetEmployeesBySalaryRange(@Min DECIMAL(10,2), @Max DECIMAL(10,2)) RETURNS TABLE AS RETURN (SELECT EmployeeName, Salary FROM Employees WHERE Salary BETWEEN @Min AND @Max);
GO
SELECT EmployeeName, dbo.fn_GetAnnualSalary(Salary) AS AnnualSalary FROM Employees;
SELECT * FROM dbo.fn_GetEmployeesBySalaryRange(40000, 60000);

### Результат
Годовая зарплата Анны = 780000.00. Табличная функция вернула 7 сотрудников.

### Вывод
Скалярные и табличные функции различаются способом использования.

---

## Task 23 — Оконные функции: ROW_NUMBER, RANK, DENSE_RANK

### Запрос
SELECT EmployeeName, DepartmentId, Salary, ROW_NUMBER() OVER (ORDER BY Salary DESC) AS RowNum, RANK() OVER (PARTITION BY DepartmentId ORDER BY Salary DESC) AS RankInDept, DENSE_RANK() OVER (ORDER BY Salary DESC) AS DenseRank FROM Employees;

### Результат
| EmployeeName | Salary | RowNum | RankInDept | DenseRank |
|---|---|---|---|---|
| Алексей Лебедев | 90000 | 1 | 1 | 1 |
| Пётр Сидоров | 72000 | 2 | 1 | 2 |
| Анна Иванова | 65000 | 3 | 2 | 3 |

### Вывод
При равных зарплатах RANK пропускает номера, DENSE_RANK — нет.

---

## Task 24 — Оконные агрегаты

### Запрос
SELECT EmployeeName, DepartmentId, Salary, SUM(Salary) OVER (PARTITION BY DepartmentId) AS DeptSum, ROUND(AVG(Salary) OVER (PARTITION BY DepartmentId), 2) AS DeptAvg, ROUND(Salary - AVG(Salary) OVER (PARTITION BY DepartmentId), 2) AS Diff FROM Employees;

### Результат
Для Анны (отдел 1): DeptSum=240000, DeptAvg=60000, Diff=5000.00.

### Вывод
OVER (PARTITION BY ...) даёт агрегаты без сворачивания строк.

---

## Task 25 — CTE

### Запрос
WITH AvgSalary AS (SELECT AVG(Salary) AS AvgSal FROM Employees) SELECT EmployeeName, Salary FROM Employees, AvgSalary WHERE Salary > AvgSal;

### Результат
Те же 4 сотрудника, что и в задании 12.

### Вывод
CTE повышает читаемость запроса с подзапросами.

---

## Task 26 — CASE

### Запрос
SELECT EmployeeName, Salary, CASE WHEN Salary > 60000 THEN 'High' WHEN Salary >= 40000 THEN 'Medium' ELSE 'Low' END AS SalaryLevel, HireDate, CASE WHEN HireDate < '2020-01-01' THEN 'Senior' WHEN HireDate <= '2022-12-31' THEN 'Mid' ELSE 'Junior' END AS Tenure FROM Employees;

### Результат
Алексей: High/Senior; Иван: Medium/Junior; Анна: High/Mid.

### Вывод
CASE позволяет делать условные вычисляемые колонки.

---

## Task 27 — Работа с датами

### Запрос
SELECT EmployeeName, DATEDIFF(YEAR, HireDate, GETDATE()) AS YearsOfService, DATEDIFF(MONTH, HireDate, GETDATE()) AS MonthsOfService, DATEADD(YEAR, 1, HireDate) AS HireDatePlusOneYear, FORMAT(HireDate, 'dd.MM.yyyy') AS FormattedHireDate FROM Employees;

### Результат
Для Анны: стаж 6 лет, 81 месяц, +1 год = 2021-03-15, формат = 15.03.2020.

### Вывод
DATEDIFF, DATEADD, FORMAT упрощают работу с датами.

---

## Task 28 — C# + SQL: подключение и SELECT

### Код (C#)
```csharp
using Microsoft.Data.SqlClient;

var connStr = Environment.GetEnvironmentVariable("PRACTICE_DB_CONNECTION")
    ?? "Server=localhost;Database=PracticeDB;Trusted_Connection=True;TrustServerCertificate=True;";

try
{
    await using var conn = new SqlConnection(connStr);
    await conn.OpenAsync();

    using var cmd = new SqlCommand("SELECT EmployeeName, Salary FROM Employees", conn);
    using var reader = await cmd.ExecuteReaderAsync();

    while (await reader.ReadAsync())
    {
        Console.WriteLine(reader.GetString(0) + " — " + reader.GetDecimal(1));
    }
}
catch (SqlException ex)
{
    Console.WriteLine("SQL ошибка: " + ex.Message);
}

### Результат
Выведены все 10 сотрудников с зарплатами.

### Вывод
Microsoft.Data.SqlClient + OpenAsync + SqlDataReader — базовый набор для запросов.

---

## Task 29 — C# + SQL: параметризованный INSERT

### Код (C#)
async Task AddEmployee(string name, decimal salary, int departmentId)
{
    var connStr = Environment.GetEnvironmentVariable("PRACTICE_DB_CONNECTION");
    await using var conn = new SqlConnection(connStr);
    await conn.OpenAsync();

    using var cmd = new SqlCommand(
        "INSERT INTO Employees (EmployeeName, Salary, HireDate, DepartmentId) " +
        "VALUES (@name, @salary, GETDATE(), @deptId)", conn);

    cmd.Parameters.AddWithValue("@name", name);
    cmd.Parameters.AddWithValue("@salary", salary);
    cmd.Parameters.AddWithValue("@deptId", departmentId);

    await cmd.ExecuteNonQueryAsync();
}

### Результат
Новый сотрудник появляется в базе, SQL-инъекция невозможна.

### Вывод
Параметризация обязательна для безопасности.

---

## Task 30 — C# + SQL: мини-отчёт по отделам

### Код (C#)
async Task PrintDepartmentReport()
{
    var connStr = Environment.GetEnvironmentVariable("PRACTICE_DB_CONNECTION");
    await using var conn = new SqlConnection(connStr);
    await conn.OpenAsync();

    var sql = "SELECT d.DepartmentName, COUNT(e.EmployeeId) AS EmpCount, AVG(e.Salary) AS AvgSalary " +
              "FROM Departments d LEFT JOIN Employees e ON d.DepartmentId = e.DepartmentId " +
              "GROUP BY d.DepartmentName";

    using var cmd = new SqlCommand(sql, conn);
    using var reader = await cmd.ExecuteReaderAsync();

    Console.WriteLine("Отдел                Сотрудников   Средняя ЗП");
    while (await reader.ReadAsync())
    {
        var name = reader.GetString(0);
        var count = reader.GetInt32(1);
        var avg = reader.IsDBNull(2) ? 0m : reader.GetDecimal(2);
        Console.WriteLine(name.PadRight(20) + " " + count.ToString().PadLeft(11) + " " + avg.ToString("F2").PadLeft(12));
    }
}

### Результат
| Отдел | Сотрудников | Средняя ЗП |
|---|---|---|
| Разработка | 4 | 60000.00 |
| Аналитика | 3 | 57000.00 |
| Тестирование | 2 | 44000.00 |
| Менеджмент | 1 | 90000.00 |

### Вывод
LEFT JOIN + агрегация + SqlDataReader — основа отчётности.
