public interface ICloneable
{
    public drobas Clone();
}
public interface GetNum
{
    public float FlNum(drobas a);
    public void SetDel(int val);
    public void SetZnam(int val);
}
public class drobas : ICloneable, GetNum
{
    private int _del;
    private int _znam;

    public int Del
    {
        get { return _del; }
        set { _del = value; }
    }
    public int Znam
    {
        get { return _znam; }
        set { if (value == 0) { throw new ArgumentException("Знаменатель не должен быть 0"); } _znam = value; }
    }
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
    public static drobas operator +(drobas a, drobas b)
    {
        return new drobas(a._del * b._znam + b._del * a._znam, a._znam * b._znam);
    }
    public static drobas operator +(drobas a, int b)
    {
        return new drobas(a._del + a._znam * b, a._znam);
    }
    public static drobas operator +(int b, drobas a)
    {
        return new drobas(a._del + a._znam * b, a._znam);
    }
    //-
    public static drobas operator -(drobas a, drobas b)
    {
        return new drobas(a._del * b._znam - b._del * a._znam, a._znam * b._znam);
    }
    public static drobas operator -(int b, drobas a)
    {
        return new drobas(a._znam * b - a._del, a._znam);
    }
    public static drobas operator -(drobas a, int b)
    {
        return new drobas(a._del - a._znam * b, a._znam);
    }
    //*
    public static drobas operator *(drobas a, drobas b)
    {
        return new drobas(a._del * b._del, a._znam * b._znam);
    }
    public static drobas operator *(drobas a, int b)
    {
        return new drobas(a._del * b, a._znam);
    }
    public static drobas operator *(int b, drobas a)
    {
        return new drobas(a._del * b, a._znam);
    }
    // /
    public static drobas operator /(drobas a, drobas b)
    {
        return new drobas(a._del * b._znam, a._znam * b._del);
    }
    public static drobas operator /(drobas a, int b)
    {
        return new drobas(a._del, a._znam * b);
    }
    public static drobas operator /(int b, drobas a)
    {
        return new drobas(a._znam * b, a._del);
    }
    public override bool Equals(object? obj)
    {   
        if (obj is not drobas other)
        {
            return false;
        }
        return this.Del == other.Del && this.Znam == other.Znam;
    }
    public drobas Clone()
    {
        return new drobas(_del, _znam);
    }
    public float FlNum(drobas a)
    {
        return (float)a._del / a._znam;
    }
    public void SetDel(int val)
    {
        _del = val;
    }
    public void SetZnam(int val)
    {   if (val < 0)
        {
            _del = -_del;
            val = -val;
        }

        Znam = val;
    }

    public override string ToString()
    {
        return $"{Del}/{Znam}";
    }
}