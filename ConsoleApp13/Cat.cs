/// <summary>Объект, способный мяукать.</summary>
public interface IMeowable
{
    /// <summary>Мяукнуть один раз.</summary>
    public void meow();
}
/// <summary>Кот.</summary>
public class Cat : IMeowable
{
    private string _name;
    /// <summary>Имя кота.</summary>
    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }
    /// <summary>Создаёт кота.</summary>
    /// <param name="name">Имя.</param>
    /// <exception cref="ArgumentException">Имя пустое.</exception>
    public Cat(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) { throw new ArgumentException("Имя не должно быть пустым"); }
        _name = name;
    }
    /// <summary>Строит строку из n мяуканий.</summary>
    /// <param name="n">Количество «мяу».</param>
    /// <returns>Результат: строит строку из n мяуканий.</returns>
    public string Meow(int n)
    {
        if (n <= 0) { return ""; }
        string s = $"{Name}: мяу";
        for (int i = 1; i < n; i++)
        {
            s += "-мяу";
        }
        s += "!";
        return s;
    }
    /// <summary>Мяукает один раз, выводя это на экран.</summary>
    public void meow()
    {
        Console.WriteLine($"{Name}: мяу!");

    }
    /// <summary>Вызывает мяуканье у всех объектов.</summary>
    /// <param name="items">Мяукающие объекты.</param>
    public static void MeowAll(IEnumerable<IMeowable> items)
    {
        foreach (var item in items)
        {
            item.meow();
        }
    }
    /// <summary>Строка вида «кот: Имя».</summary>
    /// <returns>Результат: строка вида «кот: Имя».</returns>
    public override string ToString()
    {
        return $"кот: {_name}";
    }
}

/// <summary>Другой мяукающий объект (задание 4.2).</summary>
public class Robot : IMeowable
{
    /// <summary>Электронное мяуканье.</summary>
    public void meow()
    {
        Console.WriteLine("Робот: бип-мяу!");
    }
}


/// <summary>Считает мяуканья, не изменяя кота (задание 4.3).</summary>
public class MeowCounter : IMeowable
{
    private readonly IMeowable _target;

    /// <summary>Количество мяуканий.</summary>
    public int Count { get; private set; }

    /// <summary>Создаёт счётчик.</summary>
    /// <param name="target">Мяукающий объект.</param>
    public MeowCounter(IMeowable target)
    {
        ArgumentNullException.ThrowIfNull(target);
        _target = target;
    }

    /// <summary>Увеличивает счётчик и передаёт вызов объекту.</summary>
    public void meow()
    {
        Count++;
        _target.meow();
    }
}