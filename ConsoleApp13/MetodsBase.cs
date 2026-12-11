/// <summary>Расширяющие методы.</summary>
public static class MetodsBase
{


    /// <summary>Проверяет, палиндром ли строка.</summary>
    /// <param name="x">Первый аргумент.</param>
    /// <returns>Результат: проверяет, палиндром ли строка.</returns>
    public static bool IsPalindrome(this string x)
    {
        ArgumentNullException.ThrowIfNull(x);
        char[] chars = new char[x.Length];
        for (int i = x.Length - 1; i>= 0; i--)
        {
            chars[i] = x[x.Length - 1 -i];
        }
        string y = new string(chars);
        return x == y;
    }
    /// <summary>Сумма чётных чисел списка.</summary>
    /// <param name="l">Список чисел.</param>
    /// <returns>Результат: сумма чётных чисел списка.</returns>
    public static int SumEven(this List<int> l)
    {
        ArgumentNullException.ThrowIfNull(l);
        int result = 0;
        for (int i = 0; i < l.Count; i++)
        {
            if (l[i] % 2 == 0)
            {
                result += l[i];
            }
        }
        return result;
    }
}