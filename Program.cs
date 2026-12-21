using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Linq;

new MenuRunner().RunAsync().GetAwaiter().GetResult();

// ============================================================
// COMMON
// ============================================================

public interface ITask
{
    string Title { get; }
    string Description { get; }
    string[] Requirements { get; }
    Task RunAsync();
}

public static class ConsoleHelper
{
    public static void Line() => Console.WriteLine(new string('-', 50));

    public static void Header(string text)
    {
        Console.WriteLine(new string('=', 50));
        Console.WriteLine(text);
        Line();
    }

    public static string Ask(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? string.Empty;
    }

    public static int AskInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out var value)) return value;
            Console.WriteLine("Некорректное число, попробуйте ещё раз.");
        }
    }

    public static double AskDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (double.TryParse(Console.ReadLine(), out var value)) return value;
            Console.WriteLine("Некорректное число, попробуйте ещё раз.");
        }
    }

    public static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Нажмите Enter для возврата в меню...");
        Console.ReadLine();
    }
}

public static class TaskRegistry
{
    public static IReadOnlyList<ITask> Level1() => new ITask[]
    {
        new Task01_HelloWorld(), new Task02_Primitives(), new Task03_Calculator(),
        new Task04_EvenOdd(), new Task05_MultiplicationTable(), new Task06_DigitSum(),
        new Task07_StringReverse(), new Task08_FizzBuzz(), new Task09_ArrayStats(),
        new Task10_Sorting(), new Task11_MatrixDiagonal(), new Task12_Palindrome(),
        new Task13_WordCounter(), new Task14_AgeCalculator(), new Task15_GitBasics(),
    };

    public static IReadOnlyList<ITask> Level2() => new ITask[]
    {
        new Task16_StringExtensions(), new Task17_StringBuilderVsConcat(), new Task18_TryParseVsTryCatch(),
        new Task19_MyStackQueue(), new Task20_GenericsSwapMax(), new Task21_EnumDays(),
        new Task22_ParamsOverload(), new Task23_NullableDemo(), new Task24_AnimalOop(),
        new Task25_ShapeSort(), new Task26_DiscountStrategy(), new Task27_StudentSort(),
        new Task28_PointEqualsHash(), new Task29_NotificationFactory(), new Task30_BankAccountException(),
        new Task31_FileWriterDisposable(), new Task32_TemperatureValidation(), new Task33_LinqEmployees(),
        new Task34_LinqGroupWords(), new Task35_GitAdvanced(),
    };

    public static IReadOnlyList<ITask> Level3() => new ITask[]
    {
        new Task36_FindDuplicates(), new Task37_FibonacciMemo(), new Task38_ListVsLinkedList(),
        new Task39_YieldEvenNumbers(), new Task40_AsyncDownload(), new Task41_ParallelWhenAll(),
        new Task42_CancellationDemo(), new Task43_ExceptionOrder(), new Task44_TodoListJson(),
        new Task45_LibraryMiniTests(), new Task46_GitStash(), new Task47_GitRebaseSquash(),
        new Task48_GitTag(), new Task49_GitReflog(), new Task50_GitBisect(),
    };
}

// ============================================================
// MENU
// ============================================================

public class MenuRunner
{
    public async Task RunAsync()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Практикум по C# ===");
            Console.WriteLine("1. Уровень 1 — Базовый (задания 1–15)");
            Console.WriteLine("2. Уровень 2 — Средний (задания 16–35)");
            Console.WriteLine("3. Уровень 3 — Продвинутый (задания 36–50)");
            Console.WriteLine("4. Выход");
            Console.WriteLine();

            var input = ConsoleHelper.Ask("Выберите уровень: ");

            switch (input)
            {
                case "1":
                    await new LevelMenu("--- Уровень 1: Базовый ---", TaskRegistry.Level1()).ShowAsync();
                    break;
                case "2":
                    await new LevelMenu("--- Уровень 2: Средний ---", TaskRegistry.Level2()).ShowAsync();
                    break;
                case "3":
                    await new LevelMenu("--- Уровень 3: Продвинутый ---", TaskRegistry.Level3()).ShowAsync();
                    break;
                case "4":
                case "q":
                case "0":
                    return;
                default:
                    Console.WriteLine("Некорректный ввод.");
                    Console.ReadLine();
                    break;
            }
        }
    }
}

public class LevelMenu
{
    private readonly string _title;
    private readonly IReadOnlyList<ITask> _tasks;

    public LevelMenu(string title, IReadOnlyList<ITask> tasks)
    {
        _title = title;
        _tasks = tasks;
    }

    public async Task ShowAsync()
    {
        while (true)
        {
            Console.Clear();
            ConsoleHelper.Header(_title);
            for (int i = 0; i < _tasks.Count; i++)
                Console.WriteLine($"{i + 1}. {_tasks[i].Title}");
            Console.WriteLine($"{_tasks.Count + 1}. Назад");
            Console.WriteLine();

            var input = ConsoleHelper.Ask("Выберите задание: ");
            if (input == "q" || input == "0") return;

            if (!int.TryParse(input, out var choice))
            {
                Console.WriteLine("Некорректный ввод.");
                Console.ReadLine();
                continue;
            }

            if (choice == _tasks.Count + 1) return;

            if (choice < 1 || choice > _tasks.Count)
            {
                Console.WriteLine("Нет такого задания.");
                Console.ReadLine();
                continue;
            }

            await RunTaskAsync(_tasks[choice - 1]);
        }
    }

    private static async Task RunTaskAsync(ITask task)
    {
        Console.Clear();
        ConsoleHelper.Header($"Задание. {task.Title}");
        Console.WriteLine("Описание:");
        Console.WriteLine($"  {task.Description}");
        Console.WriteLine();
        Console.WriteLine("Требования:");
        foreach (var req in task.Requirements)
            Console.WriteLine($"  - {req}");
        ConsoleHelper.Line();
        Console.WriteLine("[запуск решения...]");
        Console.WriteLine();

        try { await task.RunAsync(); }
        catch (Exception ex) { Console.WriteLine($"[Ошибка выполнения]: {ex.Message}"); }

        ConsoleHelper.Pause();
    }
}

// ============================================================
// TASKS — LEVEL 1 (1–15)
// ============================================================

public class Task01_HelloWorld : ITask
{
    public string Title => "Hello, World + текущая дата";
    public string Description => "Вывести приветствие и текущую дату.";
    public string[] Requirements => new[] { "Console.WriteLine", "DateTime.Now, формат dd.MM.yyyy", "Две строки" };
    public Task RunAsync()
    {
        Console.WriteLine("Hello, World!");
        Console.WriteLine($"Сегодня: {DateTime.Now:dd.MM.yyyy}");
        return Task.CompletedTask;
    }
}

public class Task02_Primitives : ITask
{
    public string Title => "Переменные примитивных типов";
    public string Description => "Объявить переменные всех примитивных типов и вывести значения и типы.";
    public string[] Requirements => new[] { "int, long, double, float, decimal, bool, char, string", "значение и GetType().Name", "суффиксы m и f" };
    public Task RunAsync()
    {
        int i = 42; long l = 9_000_000_000L; double d = 3.14; float f = 2.71f;
        decimal m = 19.99m; bool b = true; char c = 'A'; string s = "Привет";
        Print("int", i); Print("long", l); Print("double", d); Print("float", f);
        Print("decimal", m); Print("bool", b); Print("char", c); Print("string", s);
        return Task.CompletedTask;

        static void Print<T>(string name, T value) => Console.WriteLine($"{name} = {value} ({typeof(T).Name})");
    }
}

public class Task03_Calculator : ITask
{
    public string Title => "Калькулятор с делением на ноль";
    public string Description => "Принимать два числа и оператор (+ - * /), выводить результат.";
    public string[] Requirements => new[] { "switch", "деление на ноль", "неизвестная операция", "TryParse" };
    public Task RunAsync()
    {
        double a = ConsoleHelper.AskDouble("Первое число: ");
        var op = ConsoleHelper.Ask("Оператор (+ - * /): ").Trim();
        double b = ConsoleHelper.AskDouble("Второе число: ");

        switch (op)
        {
            case "+": Console.WriteLine($"Результат: {a + b}"); break;
            case "-": Console.WriteLine($"Результат: {a - b}"); break;
            case "*": Console.WriteLine($"Результат: {a * b}"); break;
            case "/":
                if (b == 0) Console.WriteLine("Ошибка: деление на ноль невозможно.");
                else Console.WriteLine($"Результат: {a / b}");
                break;
            default: Console.WriteLine("Неизвестная операция"); break;
        }
        return Task.CompletedTask;
    }
}

public class Task04_EvenOdd : ITask
{
    public string Title => "Чётность числа (два способа)";
    public string Description => "Определить, чётное ли введённое число.";
    public string[] Requirements => new[] { "% 2 == 0", "тернарный оператор", "отдельные методы" };
    public Task RunAsync()
    {
        int n = ConsoleHelper.AskInt("Введите целое число: ");
        Console.WriteLine($"Способ 1 (%2): {MethodModulo(n)}");
        Console.WriteLine($"Способ 2 (?:): {MethodTernary(n)}");
        return Task.CompletedTask;

        static string MethodModulo(int n) => n % 2 == 0 ? "чётное" : "нечётное";
        static string MethodTernary(int n) => ((n & 1) == 0) ? "чётное" : "нечётное";
    }
}

public class Task05_MultiplicationTable : ITask
{
    public string Title => "Таблица умножения 10×10";
    public string Description => "Вывести таблицу умножения 10×10.";
    public string[] Requirements => new[] { "Вложенные циклы for", "Выровнять столбцы" };
    public Task RunAsync()
    {
        const int size = 10;
        Console.Write("    ");
        for (int j = 1; j <= size; j++) Console.Write($"{j,5}");
        Console.WriteLine();
        Console.WriteLine(new string('-', 4 + size * 5));
        for (int i = 1; i <= size; i++)
        {
            Console.Write($"{i,3} |");
            for (int j = 1; j <= size; j++) Console.Write($"{i * j,5}");
            Console.WriteLine();
        }
        return Task.CompletedTask;
    }
}

public class Task06_DigitSum : ITask
{
    public string Title => "Сумма цифр числа";
    public string Description => "Найти сумму цифр введённого числа.";
    public string[] Requirements => new[] { "строковый способ", "арифметический способ", "модуль" };
    public Task RunAsync()
    {
        long n = Math.Abs((long)ConsoleHelper.AskDouble("Введите целое число: "));
        Console.WriteLine($"Строковый способ: {SumByString(n)}");
        Console.WriteLine($"Арифметический: {SumByArithmetic(n)}");
        return Task.CompletedTask;

        static int SumByString(long n) { int sum = 0; foreach (var ch in n.ToString()) sum += int.Parse(ch.ToString()); return sum; }
        static int SumByArithmetic(long n) { int sum = 0; if (n == 0) return 0; while (n > 0) { sum += (int)(n % 10); n /= 10; } return sum; }
    }
}

public class Task07_StringReverse : ITask
{
    public string Title => "Реверс строки без LINQ";
    public string Description => "Перевернуть введённую строку.";
    public string[] Requirements => new[] { "без Array.Reverse и LINQ", "цикл for", "крайние случаи" };
    public Task RunAsync()
    {
        var input = ConsoleHelper.Ask("Введите строку: ");
        Console.WriteLine($"Результат: \"{Reverse(input)}\"");
        return Task.CompletedTask;

        static string Reverse(string s)
        {
            var chars = new char[s.Length];
            for (int i = s.Length - 1, j = 0; i >= 0; i--, j++) chars[j] = s[i];
            return new string(chars);
        }
    }
}

public class Task08_FizzBuzz : ITask
{
    public string Title => "FizzBuzz 1–100";
    public string Description => "Вывести числа 1–100 с заменами.";
    public string[] Requirements => new[] { "3→Fizz", "5→Buzz", "15→FizzBuzz", "порядок" };
    public Task RunAsync()
    {
        for (int i = 1; i <= 100; i++) Console.WriteLine(Describe(i));
        return Task.CompletedTask;
        static string Describe(int n) => n % 15 == 0 ? "FizzBuzz" : n % 3 == 0 ? "Fizz" : n % 5 == 0 ? "Buzz" : n.ToString();
    }
}

public class Task09_ArrayStats : ITask
{
    public string Title => "Массивы: min/max/sum/avg";
    public string Description => "Найти минимум, максимум, сумму и среднее без LINQ.";
    public string[] Requirements => new[] { "20 случайных", "без LINQ", "4 метода", "пустой массив" };
    public Task RunAsync()
    {
        var rnd = new Random();
        var arr = new int[20];
        for (int i = 0; i < arr.Length; i++) arr[i] = rnd.Next(1, 101);
        Console.WriteLine("Массив: " + string.Join(", ", arr));
        Console.WriteLine($"Min: {Min(arr)}");
        Console.WriteLine($"Max: {Max(arr)}");
        Console.WriteLine($"Sum: {Sum(arr)}");
        Console.WriteLine($"Avg: {Avg(arr):F2}");
        return Task.CompletedTask;

        static int Min(int[] a) { if (a.Length == 0) return 0; int m = a[0]; foreach (var x in a) if (x < m) m = x; return m; }
        static int Max(int[] a) { if (a.Length == 0) return 0; int m = a[0]; foreach (var x in a) if (x > m) m = x; return m; }
        static long Sum(int[] a) { long s = 0; foreach (var x in a) s += x; return s; }
        static double Avg(int[] a) => a.Length == 0 ? 0 : (double)Sum(a) / a.Length;
    }
}

public class Task10_Sorting : ITask
{
    public string Title => "Сортировка пузырьком + вставками";
    public string Description => "Отсортировать массив двумя алгоритмами.";
    public string[] Requirements => new[] { "BubbleSort и InsertionSort", "без LINQ", "Stopwatch 10 000" };
    public Task RunAsync()
    {
        const int size = 10_000;
        var rnd = new Random(42);
        var original = new int[size];
        for (int i = 0; i < size; i++) original[i] = rnd.Next(1, 100_000);

        var a = (int[])original.Clone();
        var b = (int[])original.Clone();

        var sw = Stopwatch.StartNew();
        BubbleSort(a);
        sw.Stop();
        var bubbleMs = sw.ElapsedMilliseconds;

        sw.Restart();
        InsertionSort(b);
        sw.Stop();
        var insertionMs = sw.ElapsedMilliseconds;

        Console.WriteLine($"BubbleSort:    {bubbleMs} мс");
        Console.WriteLine($"InsertionSort: {insertionMs} мс");

        bool same = true;
        for (int i = 0; i < size; i++) if (a[i] != b[i]) { same = false; break; }
        Console.WriteLine($"Результаты совпадают: {same}");
        return Task.CompletedTask;

        static void BubbleSort(int[] a)
        {
            for (int i = 0; i < a.Length - 1; i++)
            {
                bool swapped = false;
                for (int j = 0; j < a.Length - 1 - i; j++)
                    if (a[j] > a[j + 1]) { (a[j], a[j + 1]) = (a[j + 1], a[j]); swapped = true; }
                if (!swapped) break;
            }
        }
        static void InsertionSort(int[] a)
        {
            for (int i = 1; i < a.Length; i++)
            {
                int key = a[i], j = i - 1;
                while (j >= 0 && a[j] > key) { a[j + 1] = a[j]; j--; }
                a[j + 1] = key;
            }
        }
    }
}

public class Task11_MatrixDiagonal : ITask
{
    public string Title => "Диагональ матрицы N×N";
    public string Description => "Найти сумму элементов главной диагонали.";
    public string[] Requirements => new[] { "N ≥ 2", "случайные числа", "один цикл" };
    public Task RunAsync()
    {
        int n;
        do { n = ConsoleHelper.AskInt("Введите N (>=2): "); } while (n < 2);
        var rnd = new Random();
        var m = new int[n, n];
        for (int i = 0; i < n; i++) for (int j = 0; j < n; j++) m[i, j] = rnd.Next(1, 10);

        int sum = 0;
        for (int i = 0; i < n; i++) sum += m[i, i];

        Console.WriteLine("Матрица:");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++) Console.Write($"{m[i, j],4}");
            Console.WriteLine();
        }
        Console.WriteLine($"Сумма главной диагонали: {sum}");
        return Task.CompletedTask;
    }
}

public class Task12_Palindrome : ITask
{
    public string Title => "Палиндром (без учёта регистра/пробелов)";
    public string Description => "Проверить, является ли строка палиндромом.";
    public string[] Requirements => new[] { "игнорировать регистр", "игнорировать пробелы и пунктуацию", "без LINQ" };
    public Task RunAsync()
    {
        var s = ConsoleHelper.Ask("Введите строку: ");
        Console.WriteLine(IsPalindrome(s) ? "Это палиндром" : "Это НЕ палиндром");
        return Task.CompletedTask;

        static bool IsPalindrome(string s)
        {
            int l = 0, r = s.Length - 1;
            while (l < r)
            {
                while (l < r && !char.IsLetterOrDigit(s[l])) l++;
                while (l < r && !char.IsLetterOrDigit(s[r])) r--;
                if (char.ToLowerInvariant(s[l]) != char.ToLowerInvariant(s[r])) return false;
                l++; r--;
            }
            return true;
        }
    }
}

public class Task13_WordCounter : ITask
{
    public string Title => "Счётчик вхождений слов";
    public string Description => "Посчитать, сколько раз каждое слово встречается в тексте.";
    public string[] Requirements => new[] { "Dictionary<string, int>", "разбить текст", "нижний регистр", "сортировка по убыванию" };
    public Task RunAsync()
    {
        Console.WriteLine("Введите текст:");
        var text = Console.ReadLine() ?? string.Empty;
        var dict = CountWords(text);
        foreach (var kv in dict.OrderByDescending(kv => kv.Value))
            Console.WriteLine($"{kv.Key} → {kv.Value}");
        return Task.CompletedTask;

        static Dictionary<string, int> CountWords(string text)
        {
            var dict = new Dictionary<string, int>();
            var buffer = new StringBuilder();
            void Flush()
            {
                if (buffer.Length == 0) return;
                var w = buffer.ToString().ToLowerInvariant();
                dict[w] = dict.TryGetValue(w, out var c) ? c + 1 : 1;
                buffer.Clear();
            }
            foreach (var ch in text)
            {
                if (char.IsLetterOrDigit(ch)) buffer.Append(ch);
                else Flush();
            }
            Flush();
            return dict;
        }
    }
}

public class Task14_AgeCalculator : ITask
{
    public string Title => "Возраст по дате рождения";
    public string Description => "Вычислить точный возраст в годах, месяцах и днях.";
    public string[] Requirements => new[] { "TryParse", "учесть ДР", "ошибка при некорректной дате" };
    public Task RunAsync()
    {
        var input = ConsoleHelper.Ask("Введите дату рождения (dd.MM.yyyy): ");
        if (!DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var birth))
        {
            Console.WriteLine("Некорректная дата.");
            return Task.CompletedTask;
        }
        var today = DateTime.Today;
        if (birth > today)
        {
            Console.WriteLine("Дата в будущем.");
            return Task.CompletedTask;
        }
        var (years, months, days) = Diff(birth, today);
        Console.WriteLine($"{years} лет, {months} месяцев, {days} дней");
        return Task.CompletedTask;

        static (int, int, int) Diff(DateTime from, DateTime to)
        {
            int years = to.Year - from.Year, months = to.Month - from.Month, days = to.Day - from.Day;
            if (days < 0) { months--; var prev = to.AddMonths(-1); days += DateTime.DaysInMonth(prev.Year, prev.Month); }
            if (months < 0) { years--; months += 12; }
            return (years, months, days);
        }
    }
}

public class Task15_GitBasics : ITask
{
    public string Title => "Git: локальный репозиторий (инструкция)";
    public string Description => "Пройти базовый git-сценарий.";
    public string[] Requirements => new[] { "init + коммиты", "ветка feature/git-basics", "merge в main", "конфликт README.md", "git log в git-notes.md" };
    public Task RunAsync()
    {
        Console.WriteLine("Это git-задание. Выполняется в терминале.");
        Console.WriteLine("1) git init");
        Console.WriteLine("2) git add . && git commit -m \"feat: task 01-14\"");
        Console.WriteLine("3) git checkout -b feature/git-basics");
        Console.WriteLine("4) git commit -m \"feat: task 15 - git basics\"");
        Console.WriteLine("5) git checkout main && git merge feature/git-basics");
        Console.WriteLine("6) Смоделировать конфликт в README.md, разрешить");
        Console.WriteLine("7) git log --graph --oneline --all > git-notes.md");
        return Task.CompletedTask;
    }
}

// ============================================================
// TASKS — LEVEL 2 (16–35)
// ============================================================

public static class StringExtensions
{
    public static bool IsPalindrome(this string s)
    {
        int l = 0, r = s.Length - 1;
        while (l < r)
        {
            while (l < r && !char.IsLetterOrDigit(s[l])) l++;
            while (l < r && !char.IsLetterOrDigit(s[r])) r--;
            if (char.ToLowerInvariant(s[l]) != char.ToLowerInvariant(s[r])) return false;
            l++; r--;
        }
        return true;
    }
    public static int WordCount(this string s) => s.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;
    public static string ReverseString(this string s) { var a = s.ToCharArray(); Array.Reverse(a); return new string(a); }
}

public class Task16_StringExtensions : ITask
{
    public string Title => "Методы расширения для string";
    public string Description => "Написать extension-методы для string.";
    public string[] Requirements => new[] { "StringExtensions", "IsPalindrome, WordCount, ReverseString", "this string" };
    public Task RunAsync()
    {
        string s1 = "А роза упала на лапу Азора";
        string s2 = "hello world";
        Console.WriteLine($"'{s1}'.IsPalindrome() = {s1.IsPalindrome()}");
        Console.WriteLine($"'{s2}'.IsPalindrome() = {s2.IsPalindrome()}");
        Console.WriteLine($"'{s2}'.WordCount() = {s2.WordCount()}");
        Console.WriteLine($"'{s2}'.ReverseString() = '{s2.ReverseString()}'");
        return Task.CompletedTask;
    }
}

public class Task17_StringBuilderVsConcat : ITask
{
    public string Title => "StringBuilder vs конкатенация";
    public string Description => "Сравнить производительность.";
    public string[] Requirements => new[] { "10 000 чисел", "Stopwatch", "времена и разница" };
    public Task RunAsync()
    {
        const int count = 10_000;
        var sw = Stopwatch.StartNew();
        string concat = "";
        for (int i = 0; i < count; i++) concat += i.ToString();
        sw.Stop();
        var concatMs = sw.ElapsedMilliseconds;

        sw.Restart();
        var sb = new StringBuilder();
        for (int i = 0; i < count; i++) sb.Append(i);
        var sbStr = sb.ToString();
        sw.Stop();
        var sbMs = sw.ElapsedMilliseconds;

        Console.WriteLine($"Конкатенация: {concatMs} мс");
        Console.WriteLine($"StringBuilder: {sbMs} мс");
        Console.WriteLine($"Разница: {concatMs - sbMs} мс");
        Console.WriteLine($"Содержимое равно: {concat == sbStr}");
        return Task.CompletedTask;
    }
}

public class Task18_TryParseVsTryCatch : ITask
{
    public string Title => "TryParse vs try/catch";
    public string Description => "Сравнить обработку некорректного ввода.";
    public string[] Requirements => new[] { "TryParse", "Parse + try/catch", "отдельные методы" };
    public Task RunAsync()
    {
        foreach (var input in new[] { "123", "abc" })
        {
            Console.WriteLine($"Ввод '{input}':");
            Console.WriteLine($"  TryParse: {TryParseDemo(input, out var v1)} (value={v1})");
            Console.WriteLine($"  try/catch: {ParseDemo(input, out var v2)} (value={v2})");
        }
        return Task.CompletedTask;

        static bool TryParseDemo(string s, out int v) => int.TryParse(s, out v);
        static bool ParseDemo(string s, out int v)
        {
            try { v = int.Parse(s); return true; }
            catch (FormatException) { v = 0; return false; }
        }
    }
}

public class MyStack<T>
{
    private T[] _items = new T[4];
    private int _count;
    public int Count => _count;
    public bool IsEmpty => _count == 0;
    public void Push(T item)
    {
        if (_count == _items.Length) Array.Resize(ref _items, _items.Length * 2);
        _items[_count++] = item;
    }
    public T Pop()
    {
        if (IsEmpty) throw new InvalidOperationException("Стек пуст");
        return _items[--_count];
    }
    public T Peek()
    {
        if (IsEmpty) throw new InvalidOperationException("Стек пуст");
        return _items[_count - 1];
    }
}

public class MyQueue<T>
{
    private T[] _items = new T[4];
    private int _head, _tail, _count;
    public int Count => _count;
    public bool IsEmpty => _count == 0;
    public void Enqueue(T item)
    {
        if (_count == _items.Length) Array.Resize(ref _items, _items.Length * 2);
        _items[_tail] = item;
        _tail = (_tail + 1) % _items.Length;
        _count++;
    }
    public T Dequeue()
    {
        if (IsEmpty) throw new InvalidOperationException("Очередь пуста");
        var item = _items[_head];
        _head = (_head + 1) % _items.Length;
        _count--;
        return item;
    }
    public T Peek()
    {
        if (IsEmpty) throw new InvalidOperationException("Очередь пуста");
        return _items[_head];
    }
}

public class Task19_MyStackQueue : ITask
{
    public string Title => "Свой стек/очередь на массиве";
    public string Description => "Реализовать MyStack<T> и MyQueue<T>.";
    public string[] Requirements => new[] { "Push/Pop/Peek", "Enqueue/Dequeue/Peek", "расширение массива", "исключение на пустой" };
    public Task RunAsync()
    {
        var stack = new MyStack<int>();
        stack.Push(1); stack.Push(2); stack.Push(3);
        Console.WriteLine($"Стек: Peek={stack.Peek()}, Pop={stack.Pop()}, Count={stack.Count}");
        try { new MyStack<int>().Pop(); } catch (InvalidOperationException e) { Console.WriteLine($"Стек пуст: {e.Message}"); }

        var queue = new MyQueue<int>();
        queue.Enqueue(1); queue.Enqueue(2); queue.Enqueue(3);
        Console.WriteLine($"Очередь: Peek={queue.Peek()}, Dequeue={queue.Dequeue()}, Count={queue.Count}");
        try { new MyQueue<int>().Dequeue(); } catch (InvalidOperationException e) { Console.WriteLine($"Очередь пуста: {e.Message}"); }
        return Task.CompletedTask;
    }
}

public class Task20_GenericsSwapMax : ITask
{
    public string Title => "Обобщения: Swap<T>, Max<T>";
    public string Description => "Написать обобщённые методы.";
    public string[] Requirements => new[] { "Swap<T>", "Max<T> where T : IComparable<T>", "int, string, double" };
    public Task RunAsync()
    {
        int a = 1, b = 2; Swap(ref a, ref b); Console.WriteLine($"Swap int: {a}, {b}");
        string s1 = "a", s2 = "b"; Swap(ref s1, ref s2); Console.WriteLine($"Swap string: {s1}, {s2}");
        double d1 = 1.1, d2 = 2.2; Swap(ref d1, ref d2); Console.WriteLine($"Swap double: {d1}, {d2}");
        Console.WriteLine($"Max int: {Max(5, 9)}");
        Console.WriteLine($"Max string: {Max("apple", "banana")}");
        Console.WriteLine($"Max double: {Max(3.14, 2.71)}");
        return Task.CompletedTask;

        static void Swap<T>(ref T x, ref T y) => (x, y) = (y, x);
        static T Max<T>(T x, T y) where T : IComparable<T> => x.CompareTo(y) >= 0 ? x : y;
    }
}

public enum MyDayOfWeek { Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday }

public class Task21_EnumDays : ITask
{
    public string Title => "enum дни недели";
    public string Description => "Описать дни недели через enum и определить тип дня.";
    public string[] Requirements => new[] { "enum DayOfWeek", "IsWeekend", "GetRussianName", "все 7 дней" };
    public Task RunAsync()
    {
        foreach (MyDayOfWeek day in Enum.GetValues(typeof(MyDayOfWeek)))
            Console.WriteLine($"{day}: {GetRussianName(day)}, выходной: {IsWeekend(day)}");
        return Task.CompletedTask;

        static bool IsWeekend(MyDayOfWeek d) => d == MyDayOfWeek.Saturday || d == MyDayOfWeek.Sunday;
        static string GetRussianName(MyDayOfWeek d) => d switch
        {
            MyDayOfWeek.Monday => "Понедельник",
            MyDayOfWeek.Tuesday => "Вторник",
            MyDayOfWeek.Wednesday => "Среда",
            MyDayOfWeek.Thursday => "Четверг",
            MyDayOfWeek.Friday => "Пятница",
            MyDayOfWeek.Saturday => "Суббота",
            MyDayOfWeek.Sunday => "Воскресенье",
            _ => "?"
        };
    }
}

public class Task22_ParamsOverload : ITask
{
    public string Title => "params-метод + перегрузка";
    public string Description => "Написать метод суммы с params и его перегрузку.";
    public string[] Requirements => new[] { "Sum(params int[])", "Sum(int[])", "Sum() возвращает 0" };
    public Task RunAsync()
    {
        Console.WriteLine($"Sum(1,2,3) = {Sum(1, 2, 3)}");
        Console.WriteLine($"Sum(new[]{{1,2,3}}) = {Sum(new[] { 1, 2, 3 })}");
        Console.WriteLine($"Sum() = {Sum()}");
        return Task.CompletedTask;
    }

    private static int Sum(params int[] numbers) => numbers.Sum();
    private static int SumArray(int[] numbers) => numbers.Sum();
}

public class Task23_NullableDemo : ITask
{
    public string Title => "Nullable-типы, ??, ?.";
    public string Description => "Продемонстрировать работу с nullable.";
    public string[] Requirements => new[] { "int? FindValue(string key)", "??", "?.", "HasValue/Value" };
    public Task RunAsync()
    {
        Console.WriteLine($"Найден ключ 'a': {FindValue("a") ?? -1}");
        Console.WriteLine($"Ключ 'z': {FindValue("z") ?? -1}");

        var dict = new Dictionary<string, string?> { ["a"] = "hello" };
        Console.WriteLine($"Длина значения для 'a': {dict["a"]?.Length}");
        Console.WriteLine($"Длина значения для 'z': {dict["z"]?.Length}");

        int? x = null;
        Console.WriteLine($"HasValue: {x.HasValue}, Value: {(x.HasValue ? x.Value : -1)}");
        return Task.CompletedTask;

        static int? FindValue(string key) => key == "a" ? 42 : null;
    }
}

public abstract class Animal
{
    public string Name { get; set; }
    protected Animal(string name) { Name = name; }
    public abstract string MakeSound();
    public override string ToString() => $"{Name} ({GetType().Name}): {MakeSound()}";
}

public class Dog : Animal
{
    public Dog(string name) : base(name) { }
    public override string MakeSound() => "Гав!";
}

public class Cat : Animal
{
    public Cat(string name) : base(name) { }
    public override string MakeSound() => "Мяу!";
}

public class Bird : Animal
{
    public Bird(string name) : base(name) { }
    public override string MakeSound() => "Чирик!";
    public void Fly() => Console.WriteLine($"{Name} летит!");
}

public class Task24_AnimalOop : ITask
{
    public string Title => "ООП: Animal → Dog/Cat/Bird";
    public string Description => "Построить иерархию животных.";
    public string[] Requirements => new[] { "Animal abstract", "MakeSound, ToString", "Dog/Cat/Bird", "Bird.Fly", "List<Animal>" };
    public Task RunAsync()
    {
        var animals = new List<Animal> { new Dog("Бобик"), new Cat("Мурка"), new Bird("Кеша") };
        foreach (var a in animals)
        {
            Console.WriteLine(a);
            if (a is Bird bird) bird.Fly();
        }
        return Task.CompletedTask;
    }
}

public interface IShape
{
    double Area();
    double Perimeter();
}

public class Circle : IShape
{
    public double Radius { get; set; }
    public Circle(double radius) { Radius = radius; }
    public double Area() => Math.PI * Radius * Radius;
    public double Perimeter() => 2 * Math.PI * Radius;
    public override string ToString() => $"Circle(R={Radius:F1})";
}

public class Rectangle : IShape
{
    public double W { get; set; }
    public double H { get; set; }
    public Rectangle(double w, double h) { W = w; H = h; }
    public double Area() => W * H;
    public double Perimeter() => 2 * (W + H);
    public override string ToString() => $"Rectangle({W}x{H})";
}

public class Triangle : IShape
{
    public double A { get; set; }
    public double B { get; set; }
    public double C { get; set; }
    public Triangle(double a, double b, double c) { A = a; B = b; C = c; }
    public double Area() { double p = (A + B + C) / 2; return Math.Sqrt(p * (p - A) * (p - B) * (p - C)); }
    public double Perimeter() => A + B + C;
    public override string ToString() => $"Triangle({A},{B},{C})";
}

public class Task25_ShapeSort : ITask
{
    public string Title => "Интерфейс IShape + сортировка фигур";
    public string Description => "Реализовать интерфейс фигур и отсортировать их.";
    public string[] Requirements => new[] { "IShape", "Circle/Rectangle/Triangle", "List<IShape>", "сортировка по площади" };
    public Task RunAsync()
    {
        var shapes = new List<IShape>
        {
            new Circle(3), new Rectangle(2, 4), new Triangle(3, 4, 5), new Circle(1), new Rectangle(5, 5)
        };
        Console.WriteLine("До сортировки:");
        foreach (var s in shapes) Console.WriteLine($"{s} — S={s.Area():F2}");
        shapes.Sort((a, b) => a.Area().CompareTo(b.Area()));
        Console.WriteLine("\nПосле сортировки:");
        foreach (var s in shapes) Console.WriteLine($"{s} — S={s.Area():F2}");
        return Task.CompletedTask;
    }
}

public interface IDiscountStrategy
{
    decimal Apply(decimal price);
}

public class NoDiscount : IDiscountStrategy { public decimal Apply(decimal price) => price; }
public class VipDiscount : IDiscountStrategy { public decimal Apply(decimal price) => price * 0.9m; }
public class PromoDiscount : IDiscountStrategy { public decimal Apply(decimal price) => price * 0.8m; }

public class PriceCalculator
{
    private readonly IDiscountStrategy _strategy;
    public PriceCalculator(IDiscountStrategy strategy) { _strategy = strategy; }
    public decimal Calculate(decimal price) => _strategy.Apply(price);
}

public class Task26_DiscountStrategy : ITask
{
    public string Title => "Паттерн «Стратегия» (скидки)";
    public string Description => "Реализовать калькулятор скидок через паттерн «Стратегия».";
    public string[] Requirements => new[] { "IDiscountStrategy", "NoDiscount/VipDiscount/PromoDiscount", "PriceCalculator" };
    public Task RunAsync()
    {
        decimal price = 1000m;
        Console.WriteLine($"Без скидки: {new PriceCalculator(new NoDiscount()).Calculate(price)}");
        Console.WriteLine($"VIP (10%): {new PriceCalculator(new VipDiscount()).Calculate(price)}");
        Console.WriteLine($"Промо (20%): {new PriceCalculator(new PromoDiscount()).Calculate(price)}");
        return Task.CompletedTask;
    }
}

public class Student : IComparable<Student>
{
    public string Name { get; set; }
    public double AverageGrade { get; set; }
    public Student(string name, double avg) { Name = name; AverageGrade = avg; }
    public int CompareTo(Student? other) => other == null ? 1 : other.AverageGrade.CompareTo(AverageGrade);
    public override string ToString() => $"{Name} ({AverageGrade:F2})";
}

public class ByNameComparer : IComparer<Student>
{
    public int Compare(Student? x, Student? y) => string.Compare(x?.Name, y?.Name, StringComparison.OrdinalIgnoreCase);
}

public class Task27_StudentSort : ITask
{
    public string Title => "IComparable / IComparer<Student>";
    public string Description => "Научить Student сортироваться.";
    public string[] Requirements => new[] { "IComparable<Student>", "ByNameComparer", "List<Student>" };
    public Task RunAsync()
    {
        var list = new List<Student> { new("Анна", 4.5), new("Борис", 3.8), new("Вера", 5.0), new("Глеб", 4.2) };
        Console.WriteLine("По среднему (убывание):");
        list.Sort();
        list.ForEach(Console.WriteLine);
        Console.WriteLine("\nПо имени:");
        list.Sort(new ByNameComparer());
        list.ForEach(Console.WriteLine);
        return Task.CompletedTask;
    }
}

public class Point : IEquatable<Point>
{
    public int X { get; }
    public int Y { get; }
    public Point(int x, int y) { X = x; Y = y; }
    public bool Equals(Point? other) => other != null && X == other.X && Y == other.Y;
    public override bool Equals(object? obj) => Equals(obj as Point);
    public override int GetHashCode() => HashCode.Combine(X, Y);
    public override string ToString() => $"({X},{Y})";
}

public class Task28_PointEqualsHash : ITask
{
    public string Title => "Equals / GetHashCode для Point";
    public string Description => "Переопределить Equals и GetHashCode для Point.";
    public string[] Requirements => new[] { "IEquatable<Point>", "Equals, GetHashCode", "HashSet<Point>" };
    public Task RunAsync()
    {
        var p1 = new Point(1, 2);
        var p2 = new Point(1, 2);
        Console.WriteLine($"p1.Equals(p2) = {p1.Equals(p2)}");
        Console.WriteLine($"p1 == p2 (Equals) = {p1.Equals((object)p2)}");
        var set = new HashSet<Point> { p1, p2, new Point(3, 4) };
        Console.WriteLine($"HashSet count = {set.Count} (ожидается 2)");
        return Task.CompletedTask;
    }
}

public enum NotificationType { Email, Sms, Push }

public interface INotification { void Send(string message); }
public class EmailNotification : INotification { public void Send(string m) => Console.WriteLine($"[Email] {m}"); }
public class SmsNotification : INotification { public void Send(string m) => Console.WriteLine($"[SMS] {m}"); }
public class PushNotification : INotification { public void Send(string m) => Console.WriteLine($"[Push] {m}"); }

public static class NotificationFactory
{
    public static INotification Create(NotificationType type) => type switch
    {
        NotificationType.Email => new EmailNotification(),
        NotificationType.Sms => new SmsNotification(),
        NotificationType.Push => new PushNotification(),
        _ => throw new ArgumentException("Неизвестный тип")
    };
}

public class Task29_NotificationFactory : ITask
{
    public string Title => "Паттерн «Фабрика» (уведомления)";
    public string Description => "Реализовать фабрику уведомлений.";
    public string[] Requirements => new[] { "INotification", "Email/Sms/Push", "NotificationFactory.Create", "enum" };
    public Task RunAsync()
    {
        foreach (NotificationType t in Enum.GetValues(typeof(NotificationType)))
        {
            var n = NotificationFactory.Create(t);
            n.Send($"Привет из {t}");
        }
        return Task.CompletedTask;
    }
}

public class InsufficientFundsException : Exception
{
    public InsufficientFundsException(string message) : base(message) { }
}

public class BankAccount
{
    private decimal _balance;
    public decimal Balance => _balance;
    public void Deposit(decimal amount) { _balance += amount; }
    public void Withdraw(decimal amount)
    {
        if (amount > _balance) throw new InsufficientFundsException("Недостаточно средств");
        _balance -= amount;
    }
}

public class Task30_BankAccountException : ITask
{
    public string Title => "BankAccount + свой Exception";
    public string Description => "Реализовать банковский счёт с собственным исключением.";
    public string[] Requirements => new[] { "BankAccount", "Deposit/Withdraw", "InsufficientFundsException" };
    public Task RunAsync()
    {
        var acc = new BankAccount();
        acc.Deposit(100);
        acc.Withdraw(50);
        Console.WriteLine($"Баланс: {acc.Balance}");
        try { acc.Withdraw(200); }
        catch (InsufficientFundsException e) { Console.WriteLine($"Ошибка: {e.Message}, баланс остался {acc.Balance}"); }
        return Task.CompletedTask;
    }
}

public class FileWriter : IDisposable
{
    private readonly StreamWriter _writer;
    public FileWriter(string path) { _writer = new StreamWriter(path); }
    public void Write(string text) => _writer.WriteLine(text);
    public void Dispose() => _writer.Dispose();
}

public class Task31_FileWriterDisposable : ITask
{
    public string Title => "IDisposable + using";
    public string Description => "Реализовать IDisposable для класса, работающего с файлом.";
    public string[] Requirements => new[] { "FileWriter", "Dispose", "using", "using var" };
    public Task RunAsync()
    {
        var path = "task31.txt";
        using (var fw = new FileWriter(path))
        {
            fw.Write("Строка 1");
            fw.Write("Строка 2");
        }
        using var fw2 = new FileWriter(path);
        fw2.Write("Строка 3");
        Console.WriteLine($"Файл {path} записан и закрыт. Размер: {new FileInfo(path).Length} байт");
        return Task.CompletedTask;
    }
}

public class Temperature
{
    private double _celsius;
    public double Celsius
    {
        get => _celsius;
        set
        {
            if (value < -273.15) throw new ArgumentOutOfRangeException(nameof(value), "Температура ниже абсолютного нуля");
            _celsius = value;
        }
    }
    public double Fahrenheit => _celsius * 9 / 5 + 32;
}

public class Task32_TemperatureValidation : ITask
{
    public string Title => "Свойства с валидацией (Temperature)";
    public string Description => "Класс Temperature с валидацией в set.";
    public string[] Requirements => new[] { "Celsius с проверкой", "ArgumentOutOfRangeException", "Fahrenheit только get" };
    public Task RunAsync()
    {
        var t = new Temperature();
        t.Celsius = 25;
        Console.WriteLine($"C={t.Celsius}, F={t.Fahrenheit:F1}");
        try { t.Celsius = -300; }
        catch (ArgumentOutOfRangeException e) { Console.WriteLine($"Ошибка: {e.Message}"); }
        return Task.CompletedTask;
    }
}

public class Employee
{
    public string Name { get; set; }
    public int Age { get; set; }
    public decimal Salary { get; set; }
    public string Department { get; set; }
    public Employee(string name, int age, decimal salary, string dept) { Name = name; Age = age; Salary = salary; Department = dept; }
    public override string ToString() => $"{Name} ({Age}), {Salary}, {Department}";
}

public class Task33_LinqEmployees : ITask
{
    public string Title => "LINQ: сотрудники";
    public string Description => "LINQ-запросы по списку сотрудников.";
    public string[] Requirements => new[] { "Employee", "10+", "топ-3 по зарплате", "средняя по отделу", "старше 30" };
    public Task RunAsync()
    {
        var employees = new List<Employee>
        {
            new("Анна", 28, 80000, "IT"), new("Борис", 35, 120000, "IT"),
            new("Вера", 42, 95000, "HR"), new("Глеб", 31, 70000, "HR"),
            new("Дина", 25, 85000, "IT"), new("Егор", 29, 75000, "Sales"),
            new("Жанна", 33, 90000, "Sales"), new("Зоя", 38, 110000, "IT"),
            new("Иван", 27, 65000, "HR"), new("Кира", 45, 130000, "Sales")
        };

        Console.WriteLine("Топ-3 по зарплате:");
        foreach (var e in employees.OrderByDescending(e => e.Salary).Take(3))
            Console.WriteLine($"  {e}");

        Console.WriteLine("\nСредняя зарплата по отделам:");
        foreach (var g in employees.GroupBy(e => e.Department))
            Console.WriteLine($"  {g.Key}: {g.Average(e => e.Salary):F2}");

        Console.WriteLine("\nСтарше 30:");
        foreach (var e in employees.Where(e => e.Age > 30))
            Console.WriteLine($"  {e}");
        return Task.CompletedTask;
    }
}

public class Task34_LinqGroupWords : ITask
{
    public string Title => "LINQ: группировка слов по первой букве";
    public string Description => "Сгруппировать слова по первой букве.";
    public string[] Requirements => new[] { "10+ слов", "GroupBy", "сортировка групп и слов" };
    public Task RunAsync()
    {
        var words = new List<string> { "apple", "banana", "apricot", "blueberry", "cherry", "avocado", "cranberry", "blackberry", "date", "fig", "elderberry", "grape" };
        foreach (var g in words.GroupBy(w => char.ToLower(w[0])).OrderBy(g => g.Key))
            Console.WriteLine($"{char.ToUpper(g.Key)}: {string.Join(", ", g.OrderBy(w => w))}");
        return Task.CompletedTask;
    }
}

public class Task35_GitAdvanced : ITask
{
    public string Title => "Git: .gitignore, .editorconfig, PR, rebase (инструкция)";
    public string Description => "Пройти продвинутый git-сценарий.";
    public string[] Requirements => new[] { ".gitignore + .editorconfig", "feature/task-35, Conventional Commits", "PR", "rebase -i squash" };
    public Task RunAsync()
    {
        Console.WriteLine("Продвинутое git-задание:");
        Console.WriteLine("1) Добавить .gitignore и .editorconfig -> commit 'chore: add gitignore and editorconfig'");
        Console.WriteLine("2) git checkout -b feature/task-35");
        Console.WriteLine("3) 2-3 коммита по Conventional Commits");
        Console.WriteLine("4) git push origin feature/task-35");
        Console.WriteLine("5) Открыть Pull Request в main на GitHub");
        Console.WriteLine("6) Смержить PR (squash-merge)");
        Console.WriteLine("7) git checkout -b feature/rebase-demo");
        Console.WriteLine("8) 3 коммита, git rebase -i HEAD~3 (squash)");
        Console.WriteLine("9) git log --oneline > git-notes.md");
        return Task.CompletedTask;
    }
}

// ============================================================
// TASKS — LEVEL 3 (36–50)
// ============================================================

public class Task36_FindDuplicates : ITask
{
    public string Title => "Дубликаты в List (HashSet + GroupBy)";
    public string Description => "Найти дубликаты двумя способами.";
    public string[] Requirements => new[] { "HashSet", "GroupBy", "отдельные методы" };
    public Task RunAsync()
    {
        var list = new List<int> { 1, 2, 3, 2, 4, 5, 3, 6, 7, 1 };
        var d1 = FindByHashSet(list);
        var d2 = FindByGroupBy(list);
        Console.WriteLine($"HashSet: {string.Join(", ", d1)}");
        Console.WriteLine($"GroupBy: {string.Join(", ", d2)}");
        return Task.CompletedTask;

        static List<int> FindByHashSet(List<int> items)
        {
            var seen = new HashSet<int>();
            var dup = new HashSet<int>();
            foreach (var x in items) if (!seen.Add(x)) dup.Add(x);
            return dup.ToList();
        }
        static List<int> FindByGroupBy(List<int> items) =>
            items.GroupBy(x => x).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
    }
}

public class Task37_FibonacciMemo : ITask
{
    public string Title => "Мемоизация Фибоначчи через Dictionary";
    public string Description => "Реализовать мемоизированную функцию Фибоначчи.";
    public string[] Requirements => new[] { "рекурсивная версия", "Dictionary<int,long>", "Stopwatch, N=30-35" };
    public Task RunAsync()
    {
        const int n = 35;
        var sw = Stopwatch.StartNew();
        var f1 = FibNaive(n);
        sw.Stop();
        var naiveMs = sw.ElapsedMilliseconds;

        sw.Restart();
        var memo = new Dictionary<int, long>();
        var f2 = FibMemo(n, memo);
        sw.Stop();
        var memoMs = sw.ElapsedMilliseconds;

        Console.WriteLine($"Naive: {f1}, {naiveMs} мс");
        Console.WriteLine($"Memo:  {f2}, {memoMs} мс");
        return Task.CompletedTask;

        static long FibNaive(int n) => n <= 1 ? n : FibNaive(n - 1) + FibNaive(n - 2);
        static long FibMemo(int n, Dictionary<int, long> m)
        {
            if (n <= 1) return n;
            if (m.TryGetValue(n, out var v)) return v;
            return m[n] = FibMemo(n - 1, m) + FibMemo(n - 2, m);
        }
    }
}

public class Task38_ListVsLinkedList : ITask
{
    public string Title => "List<T> vs LinkedList<T> (бенчмарк)";
    public string Description => "Сравнить вставку в середину.";
    public string[] Requirements => new[] { "100 000 элементов", "1000 вставок в середину", "Stopwatch" };
    public Task RunAsync()
    {
        const int size = 100_000, inserts = 1000;
        var list = new List<int>(Enumerable.Range(0, size));
        var sw = Stopwatch.StartNew();
        for (int i = 0; i < inserts; i++) list.Insert(list.Count / 2, i);
        sw.Stop();
        var listMs = sw.ElapsedMilliseconds;

        var linked = new LinkedList<int>(Enumerable.Range(0, size));
        var node = linked.First!;
        for (int i = 0; i < size / 2; i++) node = node.Next!;

        sw.Restart();
        for (int i = 0; i < inserts; i++) linked.AddBefore(node, i);
        sw.Stop();
        var linkedMs = sw.ElapsedMilliseconds;

        Console.WriteLine($"List.Insert:       {listMs} мс");
        Console.WriteLine($"LinkedList.AddBefore: {linkedMs} мс");
        Console.WriteLine("LinkedList быстрее на вставке в середину, так как List сдвигает все элементы после вставки.");
        return Task.CompletedTask;
    }
}

public class Task39_YieldEvenNumbers : ITask
{
    public string Title => "yield return — генератор чётных чисел";
    public string Description => "Реализовать генератор чётных чисел через yield return.";
    public string[] Requirements => new[] { "GetEvenNumbers(int max)", "yield return", "foreach", "ленивость" };
    public Task RunAsync()
    {
        foreach (var n in GetEvenNumbers(10)) Console.WriteLine($"Получено: {n}");
        return Task.CompletedTask;

        static IEnumerable<int> GetEvenNumbers(int max)
        {
            for (int i = 0; i <= max; i += 2)
            {
                Console.WriteLine($"  [генератор выдаёт {i}]");
                yield return i;
            }
        }
    }
}

public class Task40_AsyncDownload : ITask
{
    public string Title => "async/await + обработка исключений";
    public string Description => "Асинхронный метод с эмуляцией «скачивания».";
    public string[] Requirements => new[] { "DownloadAsync", "Task.Delay(1000)", "ArgumentException", "try/catch" };
    public async Task RunAsync()
    {
        try
        {
            var result = await DownloadAsync("https://example.com");
            Console.WriteLine($"Успех: {result}");
        }
        catch (Exception ex) { Console.WriteLine($"Ошибка: {ex.Message}"); }

        try
        {
            var result = await DownloadAsync("");
            Console.WriteLine($"Успех: {result}");
        }
        catch (Exception ex) { Console.WriteLine($"Ошибка: {ex.Message}"); }

        static async Task<string> DownloadAsync(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) throw new ArgumentException("URL не может быть пустым");
            await Task.Delay(1000);
            return $"Данные с {url}";
        }
    }
}

public class Task41_ParallelWhenAll : ITask
{
    public string Title => "Task.WhenAll — параллельно 10 задач";
    public string Description => "Запустить 10 задач параллельно и сравнить с последовательным выполнением.";
    public string[] Requirements => new[] { "WorkAsync(int id)", "последовательно и параллельно", "Stopwatch" };
    public async Task RunAsync()
    {
        var sw = Stopwatch.StartNew();
        var seq = new List<int>();
        for (int i = 0; i < 10; i++) seq.Add(await WorkAsync(i));
        sw.Stop();
        var seqMs = sw.ElapsedMilliseconds;

        sw.Restart();
        var tasks = Enumerable.Range(0, 10).Select(WorkAsync).ToArray();
        var par = await Task.WhenAll(tasks);
        sw.Stop();
        var parMs = sw.ElapsedMilliseconds;

        Console.WriteLine($"Последовательно: {seqMs} мс, сумма={seq.Sum()}");
        Console.WriteLine($"Параллельно:     {parMs} мс, сумма={par.Sum()}");
        Console.WriteLine("Параллельно быстрее, так как задачи ждут Delay одновременно.");

        static async Task<int> WorkAsync(int id) { await Task.Delay(500); return id; }
    }
}

public class Task42_CancellationDemo : ITask
{
    public string Title => "CancellationToken — отмена через 2 сек";
    public string Description => "Реализовать долгую операцию с поддержкой отмены.";
    public string[] Requirements => new[] { "LongOperationAsync", "CancellationTokenSource", "OperationCanceledException" };
    public async Task RunAsync()
    {
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2));
        try { await LongOperationAsync(cts.Token); }
        catch (OperationCanceledException) { Console.WriteLine("Операция отменена"); }

        static async Task LongOperationAsync(CancellationToken token)
        {
            for (int i = 0; i < 10; i++)
            {
                await Task.Delay(500, token);
                Console.WriteLine($"Шаг {i + 1} выполнен");
            }
        }
    }
}

public class CustomException : Exception { public CustomException(string message) : base(message) { } }

public class Task43_ExceptionOrder : ITask
{
    public string Title => "Множественные типы исключений, порядок catch";
    public string Description => "Продемонстрировать порядок обработки исключений.";
    public string[] Requirements => new[] { "FormatException", "DivideByZeroException", "CustomException", "finally" };
    public Task RunAsync()
    {
        foreach (var scenario in new[] { "format", "divide", "custom" })
        {
            try { ThrowByScenario(scenario); }
            catch (CustomException e) { Console.WriteLine($"Custom: {e.Message}"); }
            catch (DivideByZeroException e) { Console.WriteLine($"Divide: {e.Message}"); }
            catch (FormatException e) { Console.WriteLine($"Format: {e.Message}"); }
            catch (Exception e) { Console.WriteLine($"Другое: {e.Message}"); }
            finally { Console.WriteLine("завершено"); }
        }
        return Task.CompletedTask;

        static void ThrowByScenario(string s)
        {
            if (s == "format") throw new FormatException("Неверный формат");
            if (s == "divide") throw new DivideByZeroException("Деление на ноль");
            if (s == "custom") throw new CustomException("Своя ошибка");
        }
    }
}

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public bool IsDone { get; set; }
}

public class TaskRepository
{
    public string Path { get; }
    public List<TaskItem> Items { get; private set; } = new();
    public TaskRepository(string path = "tasks.json") { Path = path; Load(); }
    public void Load()
    {
        if (!File.Exists(Path)) { Items = new(); return; }
        try { Items = JsonSerializer.Deserialize<List<TaskItem>>(File.ReadAllText(Path)) ?? new(); }
        catch { Items = new(); }
    }
    public void Save() => File.WriteAllText(Path, JsonSerializer.Serialize(Items, new JsonSerializerOptions { WriteIndented = true }));
    public void Add(string title) { Items.Add(new TaskItem { Id = Items.Count + 1, Title = title, IsDone = false }); Save(); }
    public void Complete(int id) { var t = Items.FirstOrDefault(x => x.Id == id); if (t != null) { t.IsDone = true; Save(); } }
    public void Delete(int id) { Items.RemoveAll(x => x.Id == id); Save(); }
}

public class Task44_TodoListJson : ITask
{
    public string Title => "Мини-проект «Todo List» (классы + JSON)";
    public string Description => "Консольное приложение для списка задач с сохранением в JSON.";
    public string[] Requirements => new[] { "TaskItem, TaskRepository", "CRUD", "System.Text.Json, tasks.json", "меню" };
    public Task RunAsync()
    {
        var repo = new TaskRepository();
        while (true)
        {
            Console.WriteLine("\n--- Todo List ---");
            Console.WriteLine("1. Добавить\n2. Показать все\n3. Отметить выполненной\n4. Удалить\n5. Выход");
            var choice = ConsoleHelper.Ask("Выбор: ");
            if (choice == "5") break;
            switch (choice)
            {
                case "1": repo.Add(ConsoleHelper.Ask("Название: ")); break;
                case "2":
                    if (repo.Items.Count == 0) Console.WriteLine("Список пуст.");
                    else foreach (var t in repo.Items) Console.WriteLine($"[{t.Id}] {t.Title} — {(t.IsDone ? "✓" : "✗")}");
                    break;
                case "3": repo.Complete(ConsoleHelper.AskInt("ID: ")); break;
                case "4": repo.Delete(ConsoleHelper.AskInt("ID: ")); break;
            }
        }
        return Task.CompletedTask;
    }
}

public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public bool IsAvailable { get; set; } = true;
    public Book(string title, string author) { Title = title; Author = author; }
}

public class Reader
{
    public string Name { get; set; }
    public List<Book> BorrowedBooks { get; set; } = new();
    public Reader(string name) { Name = name; }
}

public class Library
{
    public List<Book> Books { get; } = new();
    public void AddBook(Book b) => Books.Add(b);
    public void Borrow(Reader r, Book b)
    {
        if (!b.IsAvailable) throw new InvalidOperationException("Книга уже выдана");
        if (r.BorrowedBooks.Count >= 3) throw new InvalidOperationException("Лимит 3 книги");
        b.IsAvailable = false;
        r.BorrowedBooks.Add(b);
    }
    public void Return(Reader r, Book b)
    {
        if (!r.BorrowedBooks.Remove(b)) throw new InvalidOperationException("Читатель не брал эту книгу");
        b.IsAvailable = true;
    }
}

public class Task45_LibraryMiniTests : ITask
{
    public string Title => "Мини-проект «Библиотека» + юнит-тесты";
    public string Description => "Классы библиотеки + тесты.";
    public string[] Requirements => new[] { "Book, Reader, Library", "лимит 3 книги", "исключения", "5+ тестов" };
    public Task RunAsync()
    {
        int passed = 0, failed = 0;
        void Check(string name, bool condition)
        {
            if (condition) { passed++; Console.WriteLine($"[PASS] {name}"); }
            else { failed++; Console.WriteLine($"[FAIL] {name}"); }
        }

        var lib = new Library();
        var book1 = new Book("1984", "Оруэлл");
        var book2 = new Book("Мастер и Маргарита", "Булгаков");
        lib.AddBook(book1); lib.AddBook(book2);
        var reader = new Reader("Иван");

        Check("Выдача книги", Run(() => { lib.Borrow(reader, book1); return !book1.IsAvailable; }));
        Check("Повторная выдача — исключение", Throws<InvalidOperationException>(() => lib.Borrow(reader, book1)));
        Check("Возврат книги", Run(() => { lib.Return(reader, book1); return book1.IsAvailable; }));
        Check("Возврат невыданной — исключение", Throws<InvalidOperationException>(() => lib.Return(reader, book2)));
        Check("Лимит 3 книг", Throws<InvalidOperationException>(() =>
        {
            var r2 = new Reader("Пётр");
            for (int i = 0; i < 4; i++) lib.AddBook(new Book($"Книга {i}", "Автор"));
            for (int i = 2; i < 5; i++) lib.Borrow(r2, lib.Books[i]);
        }));

        Console.WriteLine($"\nИтого: {passed} passed, {failed} failed");
        return Task.CompletedTask;

        static bool Run(Func<bool> f) => f();
        static bool Throws<T>(Action a) where T : Exception { try { a(); return false; } catch (T) { return true; } }
    }
}

public class Task46_GitStash : ITask
{
    public string Title => "Git: git stash / stash pop";
    public string Description => "Продемонстрировать работу со stash.";
    public string[] Requirements => new[] { "git stash", "git stash list", "git stash pop", "git-notes.md" };
    public Task RunAsync()
    {
        Console.WriteLine("1) Внести изменения в файл\n2) git stash\n3) git stash list\n4) git checkout other-branch, вернуться\n5) git stash pop\n6) git stash list до и после -> git-notes.md");
        return Task.CompletedTask;
    }
}

public class Task47_GitRebaseSquash : ITask
{
    public string Title => "Git: rebase -i (сквош коммитов)";
    public string Description => "Объединить несколько коммитов в один.";
    public string[] Requirements => new[] { "feature/squash-demo", "4 коммита", "rebase -i HEAD~4", "git log до/после в git-notes.md" };
    public Task RunAsync()
    {
        Console.WriteLine("1) git checkout -b feature/squash-demo\n2) 4 коммита\n3) git rebase -i HEAD~4 (squash)\n4) git log --oneline до и после -> git-notes.md");
        return Task.CompletedTask;
    }
}

public class Task48_GitTag : ITask
{
    public string Title => "Git: теги (v1.0.0)";
    public string Description => "Поставить аннотированный тег.";
    public string[] Requirements => new[] { "git tag -a v1.0.0", "git push origin v1.0.0", "git show v1.0.0", "git-notes.md" };
    public Task RunAsync()
    {
        Console.WriteLine("git tag -a v1.0.0 -m \"Release v1.0.0\"\ngit push origin v1.0.0\ngit tag\ngit show v1.0.0 -> git-notes.md");
        return Task.CompletedTask;
    }
}

public class Task49_GitReflog : ITask
{
    public string Title => "Git: восстановление через reflog";
    public string Description => "Удалить коммит и восстановить его.";
    public string[] Requirements => new[] { "git reset --hard HEAD~1", "git reflog", "git reset --hard <hash>", "git-notes.md" };
    public Task RunAsync()
    {
        Console.WriteLine("1) Коммит\n2) git reset --hard HEAD~1\n3) git reflog -> найти хеш\n4) git reset --hard <hash>\n5) git reflog и git log --oneline -> git-notes.md");
        return Task.CompletedTask;
    }
}

public class Task50_GitBisect : ITask
{
    public string Title => "Git: симуляция bisect (поиск плохого коммита)";
    public string Description => "Найти плохой коммит через git bisect.";
    public string[] Requirements => new[] { "10+ коммитов", "сломанная функция", "git bisect start/good/bad", "git bisect reset" };
    public Task RunAsync()
    {
        Console.WriteLine("1) 10+ коммитов, один сломан\n2) git bisect start\n3) git bisect bad\ngit bisect good <hash>\n4) На каждом шаге git bisect good/bad\n5) Найден плохой коммит\n6) git bisect reset -> git-notes.md");
        return Task.CompletedTask;
    }
}