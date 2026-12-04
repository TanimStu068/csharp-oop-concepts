using System;
class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public Book(string title, string author)
    {
        Title = title;
        Author = author;
    }

    public void Display()
    {
        Console.WriteLine($"Title : {Title}, Author : {Author}");
    }
}
class Program
{
    static void Main()
    {
        Console.Write("How many books do you want to enter? ");
        string? input = Console.ReadLine();
        int n;
        while(!int.TryParse(input, out n) || n <= 0)
        {
            Console.Write("Please enter a valid positive number: ");
            input = Console.ReadLine();
        }

        Book[] books = new Book[n];

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"Enter details for books #{i + 1}:");
            
            Console.Write("Title : ");
            string? title = Console.ReadLine() ?? "Unknown Title";

            Console.Write("Author : ");
            string? author = Console.ReadLine() ?? "Unknown author";

            books[i] = new Book(title, author);
        }

        Console.WriteLine("\n=== Book List ===");
        foreach(Book b in books)
        {
            b.Display();
        }

    }
}