class Book
{
    private string? _title;
    private string? _author;
    private string? _isbn;
    private int _pageCount;

    public Book(string title, string author, string isbn, int pageCount)
    {
        Title = title;
        Author = author;
        ISBN = isbn;
        PageCount = pageCount;
    }

    public string? Title 
    {
        get { return _title; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))  //Boşluk ve null kontrolü için string.IsNullOrWhiteSpace() metodunu kullanabilirsin
            {
                throw new Exception("Kitap ismi boşluk veya boş değer alamaz.");
            }
            else
            {
                _title = value;
            }
        }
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

    public string? ISBN     // C# ta property isimleri Pascal Case (Hepsi büyük) olur.
    {
        get { return _isbn; }
        set
        {
            if(value.Length == 13)  // ISBN değeri tam olarak 13 karakter olmalı burada onu kontrol ediyoruz "value.Length" ile
            {
                _isbn = value;
            }
            else
            {
                throw new Exception("ISBN değeri 13 karakter olmalıdır.");
            }
        }
    }

    public int PageCount    // Pascal Case : PageCount      SCREAMING_SNAKE_CASE : PAGE_COUNT
    {
        get { return _pageCount; }
        set
        {
            if(value <= 0)
            {
                throw new Exception("Sayfa sayısı sıfırdan büyük olmalıdır.");
            }
            else
            {
                _pageCount = value;
            }
        }
    }

    public string GetDetails()
    { 
        return $"{this._title} isimli kitabın\n Yazarı: {this._author}\n ISBN: {this._isbn}\n Sayfa sayısı: {this._pageCount}";
    }

}