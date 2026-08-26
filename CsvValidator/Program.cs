namespace CsvValidator;

public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
    public DateTime SignupDate { get; set; }
}

partial class Program
{
    static readonly int ExpectedArgumentCount = 1;
    static readonly string CsvFileExtension = "csv";

    static int Main(string[] args)
    {
        if (!AreConsoleArgsValid(args))
        {
            return 1;
        }
        return 0;
    }
}