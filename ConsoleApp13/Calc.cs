
/// <summary>Калькулятор на делегатах.</summary>
public class Calc
{
    /// <summary>Операция над двумя целыми числами.</summary>
    /// <param name="x">Первый аргумент.</param>
    /// <param name="y">Второй аргумент.</param>
    public delegate int MathOperation(int x, int y);

    /// <summary>Сложение.</summary>
    /// <param name="x">Первый аргумент.</param>
    /// <param name="y">Второй аргумент.</param>
    /// <returns>Результат: сложение.</returns>
    public static int Plus(int x, int y)
    {
        return x + y;
    }
    /// <summary>Вычитание.</summary>
    /// <param name="x">Первый аргумент.</param>
    /// <param name="y">Второй аргумент.</param>
    /// <returns>Результат: вычитание.</returns>
    public static int Minus(int x, int y)
    {
        return x - y;
    }
    /// <summary>Умножение.</summary>
    /// <param name="x">Первый аргумент.</param>
    /// <param name="y">Второй аргумент.</param>
    /// <returns>Результат: умножение.</returns>
    public static int Proiz(int x, int y)
    {
        return x * y;
    }
    /// <summary>Выполняет переданную операцию.</summary>
    /// <param name="a">Первое значение.</param>
    /// <param name="b">Второе значение.</param>
    /// <param name="op">Операция.</param>
    /// <returns>Результат: выполняет переданную операцию.</returns>
    public static int Calculate(int a, int b, MathOperation op) 
    
    {

        ArgumentNullException.ThrowIfNull(op);
        return op(a, b);
    
    
    }
}


