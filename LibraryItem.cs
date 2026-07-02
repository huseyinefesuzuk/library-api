using System;

namespace Library_App
{
    public abstract class LibraryItem
    {
        private string? _title;
        private string? _isbn;
        private int _pageCount;
        public string? Title        // Property isimleri PascalCase(Title) _title => bir field ismi 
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
        public string? ISBN 
        {
            get { return _isbn; }
            set
            {
                if (value?.Length == 13)  // ISBN değeri tam olarak 13 karakter olmalı burada onu kontrol ediyoruz "value.Length" ile
                {
                    _isbn = value;
                }
                else
                {
                    throw new Exception("ISBN değeri 13 karakter olmalıdır.");
                }
            }
        }

        public int PageCount 
        {
            get { return _pageCount; }
            set
            {
                if(value <= 0)
                {
                    throw new Exception("Sayfa sayısı sıfır veya sıfırdan küçük olamaz.");
                }
                else
                {
                    _pageCount = value;
                }
            }
        }

        public abstract string GetDetails();
    }
}
