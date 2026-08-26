namespace CsvValidator;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine($"Number of arguments received: {args.Length}");

        foreach (var arg in args)
        {
            Console.WriteLine($"  -> {arg}");
        }    
    }
}
