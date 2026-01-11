// See https://aka.ms/new-console-template for more information


//1)

//using System;
//class Play
//{
//    public string Title { get; set; }
//    public string Author { get; set; }
//    public string Genre { get; set; }
//    public int Year { get; set; }
//    public Play(string title, string author, string genre, int year)
//    {
//        Title = title;
//        Author = author;
//        Genre = genre;
//        Year = year;
//    }
//    public void Show()
//    {
//        Console.WriteLine($"{Title}, {Author}, {Genre}, {Year}");
//    }

//    ~Play()
//    {
//        Console.WriteLine($"Destructor called for play: {Title}");
//    }
//}
//class Program
//{
//    static void Main()
//    {
//        CreatePlays();

//        GC.Collect();
//        GC.WaitForPendingFinalizers();

//        Console.WriteLine("End of program");
//    }
//    static void CreatePlays()
//    {
//        Play p1 = new Play("Hamlet", "William Shakespeare", "Tragedy", 1603);
//        Play p2 = new Play("Faust", "Johann Goethe", "Drama", 1808);
//        p1.Show();
//        p2.Show();
//    }
//}


//2)

using System;
enum StoreType
{
    Food,
    Household,
    Clothes,
    Shoes
}
class Store : IDisposable
{
    public string Name { get; set; }
    public string Address { get; set; }
    public StoreType Type { get; set; }
    private bool disposed = false;
    public Store(string name, string address, StoreType type)
    {
        Name = name;
        Address = address;
        Type = type;
    }
    public void Show()
    {
        Console.WriteLine($"{Name}, {Address}, {Type}");
    }
    public void Dispose()
    {
        if (!disposed)
        {
            Console.WriteLine("Resources released");
            disposed = true;
            GC.SuppressFinalize(this);
        }
    }
    ~Store()
    {
        Console.WriteLine("Finalizer called");
    }
}
class Program
{
    static void Main()
    {
        Store store = new Store("ATB", "Main Street 10", StoreType.Food);
        store.Show();
        store.Dispose();
        Console.WriteLine("End of program");
    }
}

