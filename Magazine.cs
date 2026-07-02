using System;

namespace Library_App
{
    public class Magazine : LibraryItem
    {
        public Magazine(string? title, string? isbn, int pageCount, int issueNumber, string? publisher)
        {
            Title = title;
            ISBN = isbn;
            PageCount = pageCount;
            IssueNumber = issueNumber;
            Publisher = publisher;
        }

        private int _issueNumber;
        private string? _publisher;

        public int IssueNumber 
        {
            get { return _issueNumber; } 
            set
            {
                if(value <= 0)
                {
                    throw new Exception("Kaçıncı sayı olduğu bilgisi sıfır veya sıfırdan küçük olamaz.");
                }
                else
                {
                    _issueNumber = value;
                }
            }
        }

        public string? Publisher
        {
            get { return _publisher; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new Exception("Yayınevi bilgisi boş olamaz.");
                }
                else
                {
                    _publisher = value;
                }
            }
        }

        public override string GetDetails()
        {
            return $"{Title} adlı derginin\n ISBN kodu : {ISBN}\n Sayfa sayısı : {PageCount} \n Sayısı : {IssueNumber}\n Yayınevi : {Publisher}";
        }
    }
}
