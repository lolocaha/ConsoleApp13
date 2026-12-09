public static class MetodsBase
{


    public static bool IsPalindrome(this string x)
    {
        char[] chars = new char[x.Length];
        for (int i = x.Length - 1; i>= 0; i--)
        {
            chars[i] = x[x.Length - 1 -i];
        }
        string y = new string(chars);
        return x == y;
    }
    public static int SumEven(this List<int> l)
    {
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