try
{
    Book book1984 = new Book("1984", "George Orwell", "9780451524935", 328);   // Değişken isimleri — C#'ta değişkenler camelCase olur, Türkçe karakter kullanılmaz:
    Console.WriteLine(book1984.GetDetails());
}

catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}


try
{
    Book sucVeCeza = new Book(" ", "Fyodor Dostoyevski", "9789750719387", 687);
    Console.WriteLine(sucVeCeza.GetDetails());
}

catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

try
{
    Book dune = new Book("Dune", "", "9780441172719", 412);
    Console.WriteLine(dune.GetDetails());
}

catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

try
{
    Book simyaci = new Book("Simyacı", "Paulo Coelho", "97897507", 188);
    Console.WriteLine(simyaci.GetDetails());
}

catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

try
{
    Book korluk = new Book("Körlük", "José Saramago", "9789750719707", 0);
    Console.WriteLine(korluk.GetDetails());
}

catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}
