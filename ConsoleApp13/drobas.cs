/// <summary>Вещественное значение и установка частей дроби.</summary>
public interface GetNum
{
    /// <summary>Вещественное значение дроби.</summary>
    /// <param name="a">Первое значение.</param>
    /// <returns>Результат: вещественное значение дроби.</returns>
    public float FlNum(drobas a);
    /// <summary>Устанавливает числитель.</summary>
    /// <param name="val">Новое значение.</param>
    public void SetDel(int val);
    /// <summary>Устанавливает знаменатель.</summary>
    /// <param name="val">Новое значение.</param>
    public void SetZnam(int val);
}
/// <summary>Дробь.</summary>
public class drobas : ICloneable, GetNum
{
    private int _del;
    private int _znam;

    /// <summary>Числитель.</summary>
    public int Del
    {
        get { return _del; }
        set { _del = value; }
    }
    /// <summary>Знаменатель, не равен 0.</summary>
    public int Znam
    {
        get { return _znam; }
        set
        {
            if (value == 0) { throw new ArgumentException("Знаменатель не должен быть 0"); }
            if (value < 0) { _del = -_del; value = -value; }
            _znam = value;
        }
    }
    /// <summary>Создаёт дробь, минус переносится в числитель.</summary>
    /// <param name="del">Числитель.</param>
    /// <param name="znam">Знаменатель.</param>
    public drobas(int del, int znam)
    {
        if (znam < 0)
        {
            del = -del;
            znam = -znam;
        }
        Del = del;
        Znam = znam;
    }
    //+
    /// <summary>Сложение с созданием новой дроби.</summary>
    /// <param name="a">Первое значение.</param>
    /// <param name="b">Второе значение.</param>
    /// <returns>Результат: сложение с созданием новой дроби.</returns>
    public static drobas operator +(drobas a, drobas b)
    {
        return new drobas(a._del * b._znam + b._del * a._znam, a._znam * b._znam);
    }
    /// <summary>Сложение с созданием новой дроби.</summary>
    /// <param name="a">Первое значение.</param>
    /// <param name="b">Второе значение.</param>
    /// <returns>Результат: сложение с созданием новой дроби.</returns>
    public static drobas operator +(drobas a, int b)
    {
        return new drobas(a._del + a._znam * b, a._znam);
    }
    /// <summary>Сложение с созданием новой дроби.</summary>
    /// <param name="b">Второе значение.</param>
    /// <param name="a">Первое значение.</param>
    /// <returns>Результат: сложение с созданием новой дроби.</returns>
    public static drobas operator +(int b, drobas a)
    {
        return new drobas(a._del + a._znam * b, a._znam);
    }
    //-
    /// <summary>Вычитание с созданием новой дроби.</summary>
    /// <param name="a">Первое значение.</param>
    /// <param name="b">Второе значение.</param>
    /// <returns>Результат: вычитание с созданием новой дроби.</returns>
    public static drobas operator -(drobas a, drobas b)
    {
        return new drobas(a._del * b._znam - b._del * a._znam, a._znam * b._znam);
    }
    /// <summary>Вычитание с созданием новой дроби.</summary>
    /// <param name="b">Второе значение.</param>
    /// <param name="a">Первое значение.</param>
    /// <returns>Результат: вычитание с созданием новой дроби.</returns>
    public static drobas operator -(int b, drobas a)
    {
        return new drobas(a._znam * b - a._del, a._znam);
    }
    /// <summary>Вычитание с созданием новой дроби.</summary>
    /// <param name="a">Первое значение.</param>
    /// <param name="b">Второе значение.</param>
    /// <returns>Результат: вычитание с созданием новой дроби.</returns>
    public static drobas operator -(drobas a, int b)
    {
        return new drobas(a._del - a._znam * b, a._znam);
    }
    //*
    /// <summary>Умножение с созданием новой дроби.</summary>
    /// <param name="a">Первое значение.</param>
    /// <param name="b">Второе значение.</param>
    /// <returns>Результат: умножение с созданием новой дроби.</returns>
    public static drobas operator *(drobas a, drobas b)
    {
        return new drobas(a._del * b._del, a._znam * b._znam);
    }
    /// <summary>Умножение с созданием новой дроби.</summary>
    /// <param name="a">Первое значение.</param>
    /// <param name="b">Второе значение.</param>
    /// <returns>Результат: умножение с созданием новой дроби.</returns>
    public static drobas operator *(drobas a, int b)
    {
        return new drobas(a._del * b, a._znam);
    }
    /// <summary>Умножение с созданием новой дроби.</summary>
    /// <param name="b">Второе значение.</param>
    /// <param name="a">Первое значение.</param>
    /// <returns>Результат: умножение с созданием новой дроби.</returns>
    public static drobas operator *(int b, drobas a)
    {
        return new drobas(a._del * b, a._znam);
    }
    // /
    /// <summary>Деление с созданием новой дроби.</summary>
    /// <param name="a">Первое значение.</param>
    /// <param name="b">Второе значение.</param>
    /// <returns>Результат: деление с созданием новой дроби.</returns>
    public static drobas operator /(drobas a, drobas b)
    {
        return new drobas(a._del * b._znam, a._znam * b._del);
    }
    /// <summary>Деление с созданием новой дроби.</summary>
    /// <param name="a">Первое значение.</param>
    /// <param name="b">Второе значение.</param>
    /// <returns>Результат: деление с созданием новой дроби.</returns>
    public static drobas operator /(drobas a, int b)
    {
        return new drobas(a._del, a._znam * b);
    }
    /// <summary>Деление с созданием новой дроби.</summary>
    /// <param name="b">Второе значение.</param>
    /// <param name="a">Первое значение.</param>
    /// <returns>Результат: деление с созданием новой дроби.</returns>
    public static drobas operator /(int b, drobas a)
    {
        return new drobas(a._znam * b, a._del);
    }
    /// <summary>Сравнивает числитель и знаменатель.</summary>
    /// <param name="obj">Объект для сравнения.</param>
    /// <returns>Результат: сравнивает числитель и знаменатель.</returns>
    public override bool Equals(object? obj)
    {
        if (obj is not drobas other)
        {
            return false;
        }
        return this.Del == other.Del && this.Znam == other.Znam;
    }
    /// <summary>Хеш-код, согласованный с Equals.</summary>
    /// <returns>Хеш числителя и знаменателя.</returns>
    public override int GetHashCode()
    {
        return HashCode.Combine(Del, Znam);
    }
    /// <summary>Создаёт копию дроби.</summary>
    /// <returns>Результат: создаёт копию дроби.</returns>
    public object Clone()
    {
        return new drobas(_del, _znam);
    }
    /// <summary>Вещественное значение переданной дроби.</summary>
    /// <param name="a">Первое значение.</param>
    /// <returns>Результат: вещественное значение переданной дроби.</returns>
    public float FlNum(drobas a)
    {
        return (float)a._del / a._znam;
    }
    /// <summary>Устанавливает числитель.</summary>
    /// <param name="val">Новое значение.</param>
    public void SetDel(int val)
    {
        _del = val;
    }
    /// <summary>Устанавливает знаменатель.</summary>
    /// <param name="val">Новое значение.</param>
    public void SetZnam(int val)
    {
        if (val < 0)
        {
            _del = -_del;
            val = -val;
        }

        Znam = val;
    }

    /// <summary>Строка «числитель/знаменатель».</summary>
    /// <returns>Результат: строка «числитель/знаменатель».</returns>
    public override string ToString()
    {
        return $"{Del}/{Znam}";
    }
}

/// <summary>Версия дроби с кэшированием вещественного значения </summary>
public class CachedDrobas : GetNum
{
    private readonly drobas _drob;
    private float _cache;
    private int _del;
    private int _znam;

    /// <summary>Оборачивает дробь.</summary>
    /// <param name="drob">Исходная дробь.</param>
    public CachedDrobas(drobas drob)
    {
        ArgumentNullException.ThrowIfNull(drob);
        _drob = drob;
    }

    /// <summary>Пересчитывает значение, только если числитель или знаменатель другие.</summary>
    /// <param name="a">Дробь.</param>
    /// <returns>Вещественное значение.</returns>
    public float FlNum(drobas a)
    {
        // _znam == 0 означает, что кэш пуст
        if (_znam == 0 || a.Del != _del || a.Znam != _znam)
        {
            Console.WriteLine("(вычисляю значение)");
            _cache = _drob.FlNum(a);
            _del = a.Del;
            _znam = a.Znam;
        }
        return _cache;
    }

    /// <summary>Устанавливает числитель исходной дроби.</summary>
    /// <param name="val">Числитель.</param>
    public void SetDel(int val)
    {
        _drob.SetDel(val);
    }

    /// <summary>Устанавливает знаменатель исходной дроби.</summary>
    /// <param name="val">Знаменатель.</param>
    public void SetZnam(int val)
    {
        _drob.SetZnam(val);
    }
}