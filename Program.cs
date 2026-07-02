using Library_App;
using System.Collections.Generic;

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


List<LibraryItem> libraryItems  = new List<LibraryItem>();

libraryItems.Add(book1984);
libraryItems.Add(sucVeCeza);
libraryItems.Add(dune);
libraryItems.Add(simyaci);
libraryItems.Add(korluk);
libraryItems.Add(wired);
libraryItems.Add(nationalGeographic);
libraryItems.Add(forbes);
libraryItems.Add(theNewYorker);
libraryItems.Add(scientificAmerican);

foreach (var i in libraryItems)
{
    Console.WriteLine(i.GetDetails());
    Console.WriteLine(new string('-', Console.WindowWidth));    // Konsol penceresinin genişliği ne kadarsa tam o en genişliğinde dinamik bir çizgi çekmesini sağlayan kod satırı.
}

book1984.Borrow();
book1984.Return();