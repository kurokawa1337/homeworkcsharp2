using System;

public class Play : IDisposable
{
    public string Title { get; set; }
    public string Author { get; set; }
    public string Genre { get; set; }
    public int Year { get; set; }

    private bool _disposed = false;

    public Play(string title, string author, string genre, int year)
    {
        Title = title;
        Author = author;
        Genre = genre;
        Year = year;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"П'єса: '{Title}', Автор: {Author}, Жанр: {Genre}, Рік: {Year}");
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                Console.WriteLine($"[Dispose] Звільнення керованих ресурсів: {Title}");
            }

            _disposed = true;
        }
    }

    ~Play()
    {
        Console.WriteLine($"[Деструктор] Спрацював збирач сміття для: {Title}");
        Dispose(false);
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("--- 1. Тестування IDisposable ---");
        using (Play play1 = new Play("Наталка Полтавка", "Іван Котляревський", "П'єса", 1819))
        {
            play1.PrintInfo();
        }

        Console.WriteLine("\n--- 2. Тестування деструктора ---");
        CreateOrphanObjects();

        GC.Collect();
        GC.WaitForPendingFinalizers();

        Console.WriteLine("\nЗавершення роботи програми.");
    }

    static void CreateOrphanObjects()
    {
        Play play2 = new Play("Лісова пісня", "Леся Українка", "Драма-феєрія", 1911);
        Play play3 = new Play("Гамлет", "Вільям Шекспір", "Трагедія", 1602);

        play2.PrintInfo();
        play3.PrintInfo();
    }
}