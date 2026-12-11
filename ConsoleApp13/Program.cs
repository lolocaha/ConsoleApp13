/// <summary>Точка входа лабораторной работы №6.</summary>
class Program
{
    /// <summary>Запускает все задания по очереди.</summary>
    static void Main()
    {
        Task1();
        Task2();
        Task3();
        Task4();
        Task5();
    }

    /// <summary>Читает целое число, повторяя запрос при ошибке.</summary>
    /// <param name="prompt">Приглашение.</param>
    /// <param name="min">Минимум.</param>
    /// <param name="max">Максимум.</param>
    /// <returns>Число из диапазона.</returns>
    private static int ReadInt(string prompt, int min = -10000, int max = 10000)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
            {
                return value;
            }
            Console.WriteLine($"Нужно целое число от {min} до {max}");
        }
    }

    /// <summary>Читает непустую строку.</summary>
    /// <param name="prompt">Приглашение.</param>
    /// <returns>Введённая строка.</returns>
    private static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            string? s = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(s))
            {
                return s.Trim();
            }
            Console.WriteLine("Строка не должна быть пустой");
        }
    }

    /// <summary>Калькулятор на делегатах.</summary>
    private static void Task1()
    {
        Console.WriteLine("\n=== Задание 1. Калькулятор ===");
        int a = ReadInt("a");
        int b = ReadInt("b");

        Calc.MathOperation plus = Calc.Plus;
        Calc.MathOperation minus = Calc.Minus;
        Calc.MathOperation proiz = Calc.Proiz;
        Console.WriteLine($"Делегаты: {plus(a, b)}, {minus(a, b)}, {proiz(a, b)}");

        Console.WriteLine($"{a} + {b} = {Calc.Calculate(a, b, Calc.Plus)}");
        Console.WriteLine($"{a} - {b} = {Calc.Calculate(a, b, Calc.Minus)}");
        Console.WriteLine($"{a} * {b} = {Calc.Calculate(a, b, Calc.Proiz)}");
    }

    /// <summary>Расширяющие методы.</summary>
    private static void Task2()
    {
        Console.WriteLine("\n=== Задание 2. Расширяющие методы ===");
        string word = ReadText("Строка");
        Console.WriteLine(word.IsPalindrome() ? "Палиндром" : "Не палиндром");

        int n = ReadInt("Сколько чисел в списке", 1, 100);
        var list = new List<int>();
        for (int i = 0; i < n; i++)
        {
            list.Add(ReadInt($"Элемент {i + 1}"));
        }
        Console.WriteLine($"Сумма чётных: {list.SumEven()}");
    }

    /// <summary>Анонимные типы.</summary>
    private static void Task3()
    {
        Console.WriteLine("\n=== Задание 3. Анонимные типы ===");
        var book = new Book { Title = "Мастер и Маргарита", Author = "М. А. Булгаков", Year = 1967 };
        var shortBook = new { book.Title, book.Author };
        Console.WriteLine($"{shortBook.Title}, {shortBook.Author}");

        var rnd = new Random();
        var points = new[]
        {
            new { X = rnd.Next(100), Y = rnd.Next(100) },
            new { X = rnd.Next(100), Y = rnd.Next(100) },
            new { X = rnd.Next(100), Y = rnd.Next(100) },
            new { X = rnd.Next(100), Y = rnd.Next(100) },
            new { X = rnd.Next(100), Y = rnd.Next(100) }
        };
        foreach (var p in points)
        {
            Console.WriteLine($"X = {p.X}, Y = {p.Y}");
        }
    }

    /// <summary>Коты и интерфейс мяуканья.</summary>
    private static void Task4()
    {
        Console.WriteLine("\n=== Задание 4. Кот ===");
        var barsik = new Cat("Барсик");
        Console.WriteLine(barsik);
        barsik.meow();
        Console.WriteLine(barsik.Meow(3));

        Console.WriteLine("-- Все мяукающие --");
        var murzik = new Cat(ReadText("Имя второго кота"));
        Cat.MeowAll(new IMeowable[] { barsik, murzik, new Robot() });

        Console.WriteLine("-- Подсчёт мяуканий --");
        var counter = new MeowCounter(barsik);
        Cat.MeowAll(new IMeowable[] { counter, counter, counter, counter, counter });
        Console.WriteLine($"Кот мяукал {counter.Count} раз");
    }

    /// <summary>Дроби.</summary>
    private static void Task5()
    {
        Console.WriteLine("\n=== Задание 5. Дроби ===");
        var f1 = new drobas(1, 3);
        var f2 = new drobas(2, 3);
        var f3 = new drobas(3, -4);
        int k = 2;

        Console.WriteLine($"{f1} + {f2} = {f1 + f2}");
        Console.WriteLine($"{f1} + {k} = {f1 + k}");
        Console.WriteLine($"{k} + {f1} = {k + f1}");
        Console.WriteLine($"{f1} - {f2} = {f1 - f2}");
        Console.WriteLine($"{f1} - {k} = {f1 - k}");
        Console.WriteLine($"{k} - {f1} = {k - f1}");
        Console.WriteLine($"{f1} * {f2} = {f1 * f2}");
        Console.WriteLine($"{f1} * {k} = {f1 * k}");
        Console.WriteLine($"{k} * {f1} = {k * f1}");
        Console.WriteLine($"{f1} / {f3} = {f1 / f3}");
        Console.WriteLine($"{f1} / {k} = {f1 / k}");
        Console.WriteLine($"{k} / {f1} = {k / f1}");
        Console.WriteLine($"({f1} + {f2}) / {f3} - 5 = {(f1 + f2) / f3 - 5}");

        var copy = (drobas)f1.Clone();
        Console.WriteLine($"Клон {copy}: Equals = {f1.Equals(copy)}, тот же объект = {ReferenceEquals(f1, copy)}");
        Console.WriteLine($"{f1} равна {f2}: {f1.Equals(f2)}");

        var drob = new drobas(1, 4);
        var cached = new CachedDrobas(drob);
        Console.WriteLine(cached.FlNum(drob));
        Console.WriteLine(cached.FlNum(drob));
        cached.SetDel(3);
        Console.WriteLine(cached.FlNum(drob));

        int del = ReadInt("Числитель своей дроби");
        int znam = ReadInt("Знаменатель");
        while (znam == 0)
        {
            znam = ReadInt("Знаменатель не может быть 0, ещё раз");
        }
        Console.WriteLine($"Ваша дробь: {new drobas(del, znam)}");
    }
}
