using Library_App;

public class Book : LibraryItem, IBorrowable
{
    private string? _author;
    private string? _genre { get; set; }

    public Book(string title, string author, string isbn, int pageCount, string? genre)
    {
        Title = title;
        Author = author;
        ISBN = isbn;
        PageCount = pageCount;
        Genre = genre;
    }

    public string? Author
    {
        get { return _author; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new Exception("Yazar ismi boşluk veya boş değer alamaz.");
            }
            else
            {
                _author = value;
            }
        }
    }

    public string? Genre
    {
        get { return _genre; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new Exception("Tür kısmı boş olamaz.");
            }
            else
            {
                _genre = value;
            }
        }
    }

    public override string GetDetails()
    { 
        return $"{Title} isimli kitabın\n Yazarı: {Author}\n ISBN: {ISBN}\n Sayfa sayısı: {PageCount}\n Türü: {Genre}";
    }

    public void Borrow()
    {
        Console.WriteLine($"{Title} isimli kitap ödünç alınmıştır.");
    }

    public void Return()
    {
        Console.WriteLine($"{Title} isimli kitap iade edilmiştir.");
    }
}