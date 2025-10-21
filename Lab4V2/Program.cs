using System;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Random rand = new Random();

        Console.WriteLine("=== Масив журналів ===");
        Child1[] journals = new Child1[3];

        for (int i = 0; i < journals.Length; i++)
        {
            string paper = rand.Next(2) == 0 ? "high" : "low";
            journals[i] = new Child1($"Journal{i + 1}", paper);
            journals[i].Metod();
            Console.WriteLine(journals[i].Info());
        }

        Console.WriteLine("\n--- Сортування журналів за ціною ---");
        Array.Sort(journals);
        foreach (var j in journals)
            Console.WriteLine(j.Info());

        // Демонстрація клонування
        var clone = (Child1)journals[0].Clone();
        Console.WriteLine("\nКлонований журнал:");
        Console.WriteLine(clone.Info());

        Console.WriteLine("\n=== Масив книг ===");
        Child2[] books = new Child2[3];

        for (int i = 0; i < books.Length; i++)
        {
            string cover = rand.Next(2) == 0 ? "hard" : "soft";
            int pages = rand.Next(100, 501);
            books[i] = new Child2($"Book{i + 1}", cover, pages);
            books[i].Metod();
            Console.WriteLine(books[i].Info());
        }

        Console.WriteLine("\n--- Сортування книг за кількістю сторінок ---");
        Array.Sort(books);
        foreach (var b in books)
            Console.WriteLine(b.Info());

        // Клонування книги
        var bookClone = (Child2)books[0].Clone();
        Console.WriteLine("\nКлонована книга:");
        Console.WriteLine(bookClone.Info());
    }
}
