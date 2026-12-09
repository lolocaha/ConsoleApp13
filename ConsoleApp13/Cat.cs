public interface IMeowable
{
    public void meow();
}
public class Cat : IMeowable
{
    private string _name;
    private int _meowcount;
    public int MeowCount
    {
        get { return _meowcount; }
        private set { _meowcount = value; }
    }

    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }
    public  Cat(string name, int meowcount)
    {
        _name = name;
        _meowcount = 0;
    }
    public string Meow(int n)
    {   if (n <= 0) { return ""; }
        string s = $"{Name}: мяу";
        for(int i = 1; i < n; i++)
        {
            s += "-мяу";
        }
        s += "!";
        return s;
    }
    public void meow()
    {
        MeowCount++;
        Console.WriteLine($"{Name}: мяу!");
        
    }
    static void MeowAll(IEnumerable<IMeowable> items)
    {
        foreach (var item in items)
        {
            item.meow();
        }
    }
    public override string ToString()
    {
        return $"кот: {_name}";
    }
}