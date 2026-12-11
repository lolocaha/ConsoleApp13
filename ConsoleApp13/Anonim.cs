
/// <summary>Книга.</summary>
class Book
{
    private string _title = "";
    private string _author = "";
    private int _year;
    /// <summary>Название.</summary>
    public string Title
    {
        get { return _title; }
        set
        {
            if (string.IsNullOrWhiteSpace(value)) { throw new ArgumentException("Название не должно быть пустым"); }
            _title = value;
        }
    }
    /// <summary>Автор.</summary>
    public string Author
    {
        get { return _author; }
        set
        {
            if (string.IsNullOrWhiteSpace(value)) { throw new ArgumentException("Автор не должен быть пустым"); }
            _author = value;
        }
    }
    /// <summary>Год издания.</summary>
    public int Year
    {
        get { return _year; }
        set
        {
            if (value < 1 || value > DateTime.Now.Year) { throw new ArgumentException("Некорректный год"); }
            _year = value;
        }
    }


}

