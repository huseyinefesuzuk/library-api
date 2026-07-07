using Library_App;
using System.Collections.Generic;

var service = new LibraryService();

Book book1984 = new Book("1984", "George Orwell", "9780451524935", 328, "Distopya");   // Değişken isimleri — C#'ta değişkenler camelCase olur, Türkçe karakter kullanılmaz:
Book sucVeCeza = new Book("Suç ve Ceza", "Fyodor Dostoyevski", "9789750719387", 687, "Psikolojik Kurgu / Klasik");
Book dune = new Book("Dune", "Frank Herbert", "9780441172719", 412, "Bilimkurgu");
Book simyaci = new Book("Simyacı", "Paulo Coelho", "9789750726439", 188, "Felsefi Kurgu");
Book korluk = new Book("Körlük", "José Saramago", "9789750719707", 336, "Distopya / Psikolojik Kurgu");

Magazine wired = new Magazine("Wired", "9771059102001", 98, 342, "Condé Nast");
Magazine nationalGeographic = new Magazine("National Geographic", "9770027935005", 120, 154, "National Geographic Society");
Magazine forbes = new Magazine("Forbes", "9770015691004", 104, 1025, "Forbes Media");
Magazine theNewYorker = new Magazine("The New Yorker", "9770028792003", 84, 5214, "Condé Nast");
Magazine scientificAmerican = new Magazine("Scientific American", "9770036873007", 112, 712, "Springer Nature");

service.AddItem(book1984);
service.AddItem(sucVeCeza);
service.AddItem(dune);
service.AddItem(simyaci);
service.AddItem(korluk);
service.AddItem(wired);
service.AddItem(nationalGeographic);
service.AddItem(forbes);
service.AddItem(theNewYorker);
service.AddItem(scientificAmerican);

foreach (var i in service.GetAllItems())
{
    Console.WriteLine(i.GetDetails());
    Console.WriteLine(new string('-', Console.WindowWidth));
}

foreach (var i in service.GetItemSortedByTitle())
{
    Console.WriteLine(i.GetDetails());
    Console.WriteLine(new string('-', Console.WindowWidth));
}

foreach (var i in service.GetItemsOver300Pages())
{
    Console.WriteLine(i.GetDetails());
    Console.WriteLine(new string('-', Console.WindowWidth));
}

var found = service.FindByISBN("9771059102001");

if (found != null)
{
    Console.WriteLine(found.GetDetails());
}
else
{
    Console.WriteLine("Bu ISBN kodunda bir ürün bulunamamıştır.");
}



Console.WriteLine(new string('-', Console.WindowWidth));

foreach (var i in service.GetTitles())
{
    Console.WriteLine(i);

}

Console.WriteLine(new string('-', Console.WindowWidth));


var group = service.GetItemsGroupedByType();

foreach (var i in group)
{
    foreach (var item in i.Value)
    {
        Console.WriteLine($"{i.Key} : {item.Title}");
    }

}