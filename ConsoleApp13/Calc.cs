
public class Calc
{
    public delegate int MathOperation(int x, int y);

    public static int Plus(int x, int y)
    {
        return x + y;
    }
    public static int Minus(int x, int y)
    {
        return x - y;
    }
    public static int Proiz(int x, int y)
    {
        return x * y;
    }
    public static int Calculate(int a, int b, MathOperation op) 
    
    {

        return op(a, b);
    
    
    }
}


