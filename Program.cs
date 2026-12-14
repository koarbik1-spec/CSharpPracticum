using System.Linq;
using System.Diagnostics;
using System.Globalization;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
new MenuRunner().Run();

// ============================================================
// COMMON
// ============================================================

public interface ITask
{
    string Title { get; }
    string Description { get; }
    string[] Requirements { get; }
    void Run();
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
        new Task01_HelloWorld(),
        new Task02_Primitives(),
        new Task03_Calculator(),
        new Task04_EvenOdd(),
        new Task05_MultiplicationTable(),
        new Task06_DigitSum(),
        new Task07_StringReverse(),
        new Task08_FizzBuzz(),
        new Task09_ArrayStats(),
        new Task10_Sorting(),
        new Task11_MatrixDiagonal(),
        new Task12_Palindrome(),
        new Task13_WordCounter(),
        new Task14_AgeCalculator(),
        new Task15_GitBasics(),
    };
}

// ============================================================
// MENU
// ============================================================

public class MenuRunner
{
    public void Run()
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
                    new LevelMenu("--- Уровень 1: Базовый ---", TaskRegistry.Level1()).Show();
                    break;
                case "2":
                case "3":
                    Console.WriteLine("Уровень пока не реализован.");
                    Console.ReadLine();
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

    public void Show()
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

            RunTask(_tasks[choice - 1]);
        }
    }

    private static void RunTask(ITask task)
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

        try
        {
            task.Run();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Ошибка выполнения]: {ex.Message}");
        }

        ConsoleHelper.Pause();
    }
}

// ============================================================
// TASKS — LEVEL 1
// ============================================================

public class Task01_HelloWorld : ITask
{
    public string Title => "Hello, World + текущая дата";
    public string Description => "Вывести приветствие и текущую дату.";
    public string[] Requirements => new[]
    {
        "Использовать Console.WriteLine",
        "Дату получить через DateTime.Now, формат dd.MM.yyyy",
        "Вывести две строки: приветствие и дату"
    };

    public void Run()
    {
        Console.WriteLine("Hello, World!");
        Console.WriteLine($"Сегодня: {DateTime.Now:dd.MM.yyyy}");
    }
}

public class Task02_Primitives : ITask
{
    public string Title => "Переменные примитивных типов";
    public string Description => "Объявить переменные всех примитивных типов и вывести значения и типы.";
    public string[] Requirements => new[]
    {
        "Минимум: int, long, double, float, decimal, bool, char, string",
        "Для каждой переменной вывести значение и GetType().Name",
        "decimal — с суффиксом m, float — с суффиксом f"
    };

    public void Run()
    {
        int i = 42;
        long l = 9_000_000_000L;
        double d = 3.14;
        float f = 2.71f;
        decimal m = 19.99m;
        bool b = true;
        char c = 'A';
        string s = "Привет";

        Print("int", i);
        Print("long", l);
        Print("double", d);
        Print("float", f);
        Print("decimal", m);
        Print("bool", b);
        Print("char", c);
        Print("string", s);
    }

    private static void Print<T>(string name, T value)
        => Console.WriteLine($"{name} = {value} ({typeof(T).Name})");
}

public class Task03_Calculator : ITask
{
    public string Title => "Калькулятор с делением на ноль";
    public string Description => "Принимать два числа и оператор (+ - * /), выводить результат.";
    public string[] Requirements => new[]
    {
        "Оператор обрабатывать через switch",
        "Деление на ноль — сообщение об ошибке, не падать",
        "Некорректный оператор — «Неизвестная операция»",
        "Ввод чисел — double.Parse или TryParse"
    };

    public void Run()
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
                if (b == 0)
                    Console.WriteLine("Ошибка: деление на ноль невозможно.");
                else
                    Console.WriteLine($"Результат: {a / b}");
                break;
            default:
                Console.WriteLine("Неизвестная операция");
                break;
        }
    }
}

public class Task04_EvenOdd : ITask
{
    public string Title => "Чётность числа (два способа)";
    public string Description => "Определить, чётное ли введённое число.";
    public string[] Requirements => new[]
    {
        "Способ 1: через % 2 == 0",
        "Способ 2: через тернарный оператор ? :",
        "Оба способа — отдельными методами"
    };

    public void Run()
    {
        int n = ConsoleHelper.AskInt("Введите целое число: ");
        Console.WriteLine($"Способ 1 (%2): {MethodModulo(n)}");
        Console.WriteLine($"Способ 2 (?:): {MethodTernary(n)}");
    }

    private static string MethodModulo(int n) => n % 2 == 0 ? "чётное" : "нечётное";

    private static string MethodTernary(int n)
    {
        bool isEven = (n & 1) == 0;
        return isEven ? "чётное" : "нечётное";
    }
}

public class Task05_MultiplicationTable : ITask
{
    public string Title => "Таблица умножения 10×10";
    public string Description => "Вывести таблицу умножения 10×10.";
    public string[] Requirements => new[]
    {
        "Вложенные циклы for",
        "Выровнять столбцы",
        "Заголовки строк/столбцов — приветствуются"
    };

    public void Run()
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
    }
}

public class Task06_DigitSum : ITask
{
    public string Title => "Сумма цифр числа";
    public string Description => "Найти сумму цифр введённого числа.";
    public string[] Requirements => new[]
    {
        "Способ 1: через ToString() и int.Parse каждой цифры",
        "Способ 2: while (n > 0) { sum += n % 10; n /= 10; }",
        "Оба способа — отдельными методами",
        "Отрицательные числа — брать модуль"
    };

    public void Run()
    {
        long n = Math.Abs((long)ConsoleHelper.AskDouble("Введите целое число: "));
        Console.WriteLine($"Строковый способ: {SumByString(n)}");
        Console.WriteLine($"Арифметический: {SumByArithmetic(n)}");
    }

    private static int SumByString(long n)
    {
        int sum = 0;
        foreach (var ch in n.ToString())
            sum += int.Parse(ch.ToString());
        return sum;
    }

    private static int SumByArithmetic(long n)
    {
        int sum = 0;
        if (n == 0) return 0;
        while (n > 0)
        {
            sum += (int)(n % 10);
            n /= 10;
        }
        return sum;
    }
}

public class Task07_StringReverse : ITask
{
    public string Title => "Реверс строки без LINQ";
    public string Description => "Перевернуть введённую строку.";
    public string[] Requirements => new[]
    {
        "Не использовать Array.Reverse и LINQ",
        "Цикл for от конца к началу или char[] с swap",
        "Пустая строка и строка из одного символа — корректно"
    };

    public void Run()
    {
        var input = ConsoleHelper.Ask("Введите строку: ");
        Console.WriteLine($"Результат: \"{Reverse(input)}\"");
    }

    private static string Reverse(string s)
    {
        var chars = new char[s.Length];
        for (int i = s.Length - 1, j = 0; i >= 0; i--, j++)
            chars[j] = s[i];
        return new string(chars);
    }
}

public class Task08_FizzBuzz : ITask
{
    public string Title => "FizzBuzz 1–100";
    public string Description => "Вывести числа 1–100 с заменами Fizz/Buzz/FizzBuzz.";
    public string[] Requirements => new[]
    {
        "Кратно 3 → Fizz",
        "Кратно 5 → Buzz",
        "Кратно 15 → FizzBuzz",
        "Иначе — число; порядок: сначала 15"
    };

    public void Run()
    {
        for (int i = 1; i <= 100; i++)
            Console.WriteLine(Describe(i));
    }

    private static string Describe(int n)
    {
        if (n % 15 == 0) return "FizzBuzz";
        if (n % 3 == 0) return "Fizz";
        if (n % 5 == 0) return "Buzz";
        return n.ToString();
    }
}

public class Task09_ArrayStats : ITask
{
    public string Title => "Массивы: min/max/sum/avg";
    public string Description => "Для массива найти минимум, максимум, сумму и среднее без LINQ.";
    public string[] Requirements => new[]
    {
        "Массив случайных чисел 1–100, размер 20",
        "Без LINQ (Min/Max/Sum/Average запрещены)",
        "4 отдельных метода",
        "Пустой массив — обработать, не падать"
    };

    public void Run()
    {
        var rnd = new Random();
        var arr = new int[20];
        for (int i = 0; i < arr.Length; i++) arr[i] = rnd.Next(1, 101);

        Console.WriteLine("Массив: " + string.Join(", ", arr));
        Console.WriteLine($"Min: {Min(arr)}");
        Console.WriteLine($"Max: {Max(arr)}");
        Console.WriteLine($"Sum: {Sum(arr)}");
        Console.WriteLine($"Avg: {Avg(arr):F2}");
    }

    private static int Min(int[] a) => a.Length == 0 ? 0 : LoopMin(a);
    private static int LoopMin(int[] a)
    {
        int m = a[0];
        foreach (var x in a) if (x < m) m = x;
        return m;
    }

    private static int Max(int[] a) => a.Length == 0 ? 0 : LoopMax(a);
    private static int LoopMax(int[] a)
    {
        int m = a[0];
        foreach (var x in a) if (x > m) m = x;
        return m;
    }

    private static long Sum(int[] a)
    {
        long s = 0;
        foreach (var x in a) s += x;
        return s;
    }

    private static double Avg(int[] a) => a.Length == 0 ? 0 : (double)Sum(a) / a.Length;
}

public class Task10_Sorting : ITask
{
    public string Title => "Сортировка пузырьком + вставками";
    public string Description => "Отсортировать массив двумя алгоритмами, замерить время.";
    public string[] Requirements => new[]
    {
        "BubbleSort и InsertionSort отдельными методами",
        "Без LINQ и Array.Sort",
        "Stopwatch на массиве 10 000 элементов",
        "Вывести оба времени"
    };

    public void Run()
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
        for (int i = 0; i < size; i++)
            if (a[i] != b[i]) { same = false; break; }
        Console.WriteLine($"Результаты совпадают: {same}");
    }

    private static void BubbleSort(int[] a)
    {
        for (int i = 0; i < a.Length - 1; i++)
        {
            bool swapped = false;
            for (int j = 0; j < a.Length - 1 - i; j++)
            {
                if (a[j] > a[j + 1])
                {
                    (a[j], a[j + 1]) = (a[j + 1], a[j]);
                    swapped = true;
                }
            }
            if (!swapped) break;
        }
    }

    private static void InsertionSort(int[] a)
    {
        for (int i = 1; i < a.Length; i++)
        {
            int key = a[i];
            int j = i - 1;
            while (j >= 0 && a[j] > key)
            {
                a[j + 1] = a[j];
                j--;
            }
            a[j + 1] = key;
        }
    }
}

public class Task11_MatrixDiagonal : ITask
{
    public string Title => "Диагональ матрицы N×N";
    public string Description => "Найти сумму элементов главной диагонали матрицы N×N.";
    public string[] Requirements => new[]
    {
        "N вводится пользователем (минимум 2)",
        "Матрица заполняется случайными числами",
        "Сумма без LINQ, в одном цикле for",
        "Вывести матрицу и сумму"
    };

    public void Run()
    {
        int n;
        do
        {
            n = ConsoleHelper.AskInt("Введите N (>=2): ");
            if (n < 2) Console.WriteLine("N должно быть >= 2.");
        } while (n < 2);

        var rnd = new Random();
        var m = new int[n, n];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                m[i, j] = rnd.Next(1, 10);

        int sum = 0;
        for (int i = 0; i < n; i++) sum += m[i, i];

        Console.WriteLine("Матрица:");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
                Console.Write($"{m[i, j],4}");
            Console.WriteLine();
        }
        Console.WriteLine($"Сумма главной диагонали: {sum}");
    }
}

public class Task12_Palindrome : ITask
{
    public string Title => "Палиндром (без учёта регистра/пробелов)";
    public string Description => "Проверить, является ли строка палиндромом.";
    public string[] Requirements => new[]
    {
        "Игнорировать регистр",
        "Игнорировать пробелы и пунктуацию",
        "Не использовать LINQ Reverse",
        "Пустая строка и строка из одного символа — палиндром"
    };

    public void Run()
    {
        var s = ConsoleHelper.Ask("Введите строку: ");
        Console.WriteLine(IsPalindrome(s) ? "Это палиндром" : "Это НЕ палиндром");
    }

    private static bool IsPalindrome(string s)
    {
        int left = 0, right = s.Length - 1;
        while (left < right)
        {
            while (left < right && !char.IsLetterOrDigit(s[left])) left++;
            while (left < right && !char.IsLetterOrDigit(s[right])) right--;

            if (char.ToLowerInvariant(s[left]) != char.ToLowerInvariant(s[right]))
                return false;

            left++;
            right--;
        }
        return true;
    }
}

public class Task13_WordCounter : ITask
{
    public string Title => "Счётчик вхождений слов";
    public string Description => "Посчитать, сколько раз каждое слово встречается в тексте.";
    public string[] Requirements => new[]
    {
        "Использовать Dictionary<string, int>",
        "Разбить текст по пробелам и пунктуации",
        "Слова — в нижний регистр",
        "Вывести пары, отсортированные по убыванию количества"
    };

    public void Run()
    {
        Console.WriteLine("Введите текст:");
        var text = Console.ReadLine() ?? string.Empty;

        var dict = CountWords(text);

        foreach (var kv in dict.OrderByDescending(kv => kv.Value))
            Console.WriteLine($"{kv.Key} → {kv.Value}");
    }

    private static Dictionary<string, int> CountWords(string text)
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

public class Task14_AgeCalculator : ITask
{
    public string Title => "Возраст по дате рождения";
    public string Description => "Вычислить точный возраст в годах, месяцах и днях.";
    public string[] Requirements => new[]
    {
        "Ввод через DateTime.TryParse (или TryParseExact)",
        "Учесть, что ДР мог ещё не наступить",
        "Вывести «X лет, Y месяцев, Z дней»",
        "Некорректная дата — сообщение об ошибке"
    };

    public void Run()
    {
        var input = ConsoleHelper.Ask("Введите дату рождения (dd.MM.yyyy): ");
        if (!DateTime.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var birth))
        {
            Console.WriteLine("Некорректная дата.");
            return;
        }

        var today = DateTime.Today;
        if (birth > today)
        {
            Console.WriteLine("Дата рождения в будущем.");
            return;
        }

        var (years, months, days) = Diff(birth, today);
        Console.WriteLine($"{years} лет, {months} месяцев, {days} дней");
    }

    private static (int years, int months, int days) Diff(DateTime from, DateTime to)
    {
        int years = to.Year - from.Year;
        int months = to.Month - from.Month;
        int days = to.Day - from.Day;

        if (days < 0)
        {
            months--;
            var prevMonth = to.AddMonths(-1);
            days += DateTime.DaysInMonth(prevMonth.Year, prevMonth.Month);
        }
        if (months < 0)
        {
            years--;
            months += 12;
        }
        return (years, months, days);
    }
}

public class Task15_GitBasics : ITask
{
    public string Title => "Git: локальный репозиторий (задание-инструкция)";
    public string Description => "Пройти базовый git-сценарий: init, коммиты, ветка, merge, конфликт, git log --graph.";
    public string[] Requirements => new[]
    {
        "git init + 2–3 осмысленных коммита",
        "Ветка feature/git-basics, коммит, merge в main",
        "Смоделировать конфликт в README.md и разрешить вручную",
        "Сохранить вывод git log --graph --oneline --all в git-notes.md"
    };

    public void Run()
    {
        Console.WriteLine("Это git-задание. Выполняется в терминале вручную.");
        Console.WriteLine();
        Console.WriteLine("Шаги:");
        Console.WriteLine("  1) git init");
        Console.WriteLine("  2) git add . && git commit -m \"feat: task 01-14\"");
        Console.WriteLine("  3) git checkout -b feature/git-basics");
        Console.WriteLine("  4) git commit -m \"feat: task 15 - git basics\"");
        Console.WriteLine("  5) git checkout main && git merge feature/git-basics");
        Console.WriteLine("  6) Смоделировать конфликт в README.md, разрешить");
        Console.WriteLine("  7) git log --graph --oneline --all > git-notes.md");
        Console.WriteLine();
        Console.WriteLine("Результат проверяется по репозиторию, а не по консоли.");
    }
}